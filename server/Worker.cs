using lab4_13.Server.api;

namespace lab4_13.Server;

public class Worker : BackgroundService
{
    private readonly TcpServer _server;
    private readonly ILogger<Worker> _logger;
    private readonly IHostApplicationLifetime _lifetime;

    public Worker(TcpServer server, ILogger<Worker> logger, IHostApplicationLifetime lifetime)
    {
        _server = server;
        _logger = logger;
        _lifetime = lifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await _server.StartAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // штатна зупинка
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Сервер зупинено через критичну помилку: {Message}", ex.Message);
            Environment.ExitCode = 1;
            _lifetime.StopApplication();
        }
    }
}
