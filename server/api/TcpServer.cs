using System.Net;
using System.Net.Sockets;
using System.Text;
using lab4_13.Server.api.Protocol;

namespace lab4_13.Server.api;

/// <summary>
/// TCP-сервер: одне з'єднання = один JSON-запит (до '\n' або до закриття запису клієнтом) і одна JSON-відповідь.
/// Захист від зависань: таймаут читання, ліміт розміру запиту, ліміт одночасних з'єднань,
/// окремий DI-scope (і DbContext) на кожен запит, жодних необроблених винятків у фонових задачах.
/// </summary>
public class TcpServer
{
    private const int MaxRequestBytes = 64 * 1024;
    private const int MaxConnections = 100;
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CommandDispatcher _dispatcher;
    private readonly ILogger<TcpServer> _logger;
    private readonly int _port;

    public TcpServer(IServiceScopeFactory scopeFactory, CommandDispatcher dispatcher, IConfiguration config, ILogger<TcpServer> logger)
    {
        _scopeFactory = scopeFactory;
        _dispatcher = dispatcher;
        _logger = logger;
        _port = config.GetValue("Server:Port", 5055);
    }

    public async Task StartAsync(CancellationToken ct)
    {
        if (_port is < 1 or > 65535)
            throw new InvalidOperationException($"Некоректний порт {_port} у налаштуванні Server:Port (дозволено 1–65535).");

        var listener = new TcpListener(IPAddress.Any, _port);
        try
        {
            listener.Start();
        }
        catch (SocketException ex)
        {
            _logger.LogCritical("Не вдалося запустити сервер на порту {Port}: {Reason}. Імовірно, порт зайнятий іншою програмою " +
                                "(на macOS порт 5000 займає AirPlay). Змініть Server:Port у appsettings.json.", _port, ex.Message);
            throw;
        }

        _logger.LogInformation("TCP-сервер запущено на порту {Port}. Зупинка – Ctrl+C.", _port);
        using var limiter = new SemaphoreSlim(MaxConnections);
        await using var registration = ct.Register(listener.Stop);

        while (!ct.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await listener.AcceptTcpClientAsync(ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex) when (ct.IsCancellationRequested)
            {
                _logger.LogDebug(ex, "Зупинка прийому з'єднань");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Помилка прийому з'єднання – продовжую роботу");
                await Task.Delay(100, CancellationToken.None);
                continue;
            }

            _ = Task.Run(() => HandleSafeAsync(client, limiter, ct));
        }

        listener.Stop();
        _logger.LogInformation("TCP-сервер зупинено.");
    }

    private async Task HandleSafeAsync(TcpClient client, SemaphoreSlim limiter, CancellationToken serverCt)
    {
        using (client)
        {
            try
            {
                using var stream = client.GetStream();
                if (!await limiter.WaitAsync(0, serverCt))
                {
                    await WriteAsync(stream, Responses.Fail("BUSY", "Сервер перевантажено, спробуйте пізніше."), CancellationToken.None);
                    return;
                }

                try
                {
                    await ProcessAsync(client, stream, serverCt);
                }
                finally
                {
                    limiter.Release();
                }
            }
            catch (OperationCanceledException)
            {
                // зупинка сервера
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необроблена помилка під час обслуговування клієнта");
            }
        }
    }

    private async Task ProcessAsync(TcpClient client, NetworkStream stream, CancellationToken serverCt)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(serverCt);
        cts.CancelAfter(RequestTimeout);
        string reply;
        bool drain = false;
        try
        {
            var json = await ReadRequestAsync(stream, cts.Token);
            using var scope = _scopeFactory.CreateScope();
            reply = await _dispatcher.HandleAsync(json, scope.ServiceProvider, cts.Token);
        }
        catch (AppException ex)
        {
            reply = Responses.Fail(ex.Code, ex.Message);
            drain = ex.Code == "TOO_LARGE";
        }
        catch (OperationCanceledException) when (!serverCt.IsCancellationRequested)
        {
            _logger.LogWarning("Клієнт {Remote} не надіслав повний запит за {Sec} с", client.Client.RemoteEndPoint, RequestTimeout.TotalSeconds);
            reply = Responses.Fail("TIMEOUT", "Час очікування запиту вичерпано.");
        }

        using var writeCts = CancellationTokenSource.CreateLinkedTokenSource(serverCt);
        writeCts.CancelAfter(TimeSpan.FromSeconds(5));
        await WriteAsync(stream, reply, writeCts.Token);
        if (drain) await DrainAsync(client, stream);
    }

    /// <summary>Читає запит до '\n' або до закриття запису клієнтом, не більше 64 КБ.</summary>
    private static async Task<string> ReadRequestAsync(NetworkStream stream, CancellationToken ct)
    {
        var buffer = new byte[4096];
        using var ms = new MemoryStream();
        while (true)
        {
            var n = await stream.ReadAsync(buffer, ct);
            if (n == 0) break;
            var nl = Array.IndexOf(buffer, (byte)'\n', 0, n);
            var take = nl >= 0 ? nl : n;
            ms.Write(buffer, 0, take);
            if (ms.Length > MaxRequestBytes)
                throw new AppException("TOO_LARGE", "Запит завеликий (максимум 64 КБ).");
            if (nl >= 0) break;
        }

        return Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
    }

    private static async Task WriteAsync(NetworkStream stream, string json, CancellationToken ct)
    {
        try
        {
            await stream.WriteAsync(Encoding.UTF8.GetBytes(json), ct);
            await stream.FlushAsync(ct);
        }
        catch (IOException)
        {
            // клієнт вже відключився – відповідати нікому
        }
    }

    /// <summary>Після відповіді на завеликий запит вичитуємо залишок, щоб закриття не скинуло з'єднання (RST) раніше, ніж клієнт прочитає відповідь.</summary>
    private static async Task DrainAsync(TcpClient client, NetworkStream stream)
    {
        try
        {
            client.Client.Shutdown(SocketShutdown.Send);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var buffer = new byte[8192];
            long total = 0;
            while (total < 4 * 1024 * 1024 && await stream.ReadAsync(buffer, cts.Token) > 0) total += buffer.Length;
        }
        catch (Exception)
        {
            // не критично
        }
    }
}
