using System.Diagnostics;
using System.Text.Json;
using lab4_13.Server.api.Models;
using lab4_13.Server.api.Protocol;
using lab4_13.Server.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab4_13.Server.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь.</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(ILogger<CommandDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        try
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new AppException("BAD_JSON", "Порожній запит: очікується JSON-об'єкт.");

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON.");
            }

            using (doc)
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON-об'єкт.");

                var req = new Req(doc.RootElement);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                _logger.LogInformation("{Command} → OK ({Ms} мс)", command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Command} → {Code}: {Message}", command, ex.Code, ex.Message);
            return Responses.Fail(ex.Code, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // таймаут/зупинку обробляє TcpServer
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "{Command}: помилка запису в БД", command);
            return Responses.Fail("DB_ERROR", "Не вдалося зберегти дані в базі. Спробуйте ще раз.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Command}: непередбачена помилка", command);
            return Responses.Fail("INTERNAL", "Внутрішня помилка сервера. Спробуйте пізніше.");
        }
    }

    private async Task<string> ExecuteAsync(string command, Req req, IServiceProvider sp, CancellationToken ct)
    {
        var auth = sp.GetRequiredService<AuthService>();
        switch (command)
        {
            case "ping":
                return Responses.Ok(new { time = DateTime.Now.ToString("s") });

            case "register":
            {
                var id = await auth.RegisterAsync(req.String("email", 120), req.String("password", 100, allowEmpty: true), ct);
                return Responses.Ok(new { userId = id }, "Реєстрація успішна. Тепер увійдіть у систему.");
            }
            case "login":
            {
                var r = await auth.LoginAsync(req.String("email", 120), req.String("password", 100, allowEmpty: true), ct);
                return Responses.Ok(new { userId = r.UserId, email = r.Email, token = r.Token, expiresAt = r.ExpiresAt.ToString("s") });
            }
            case "logout":
            {
                await auth.LogoutAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(null, "Ви успішно вийшли з системи.");
            }

            case "searchcarseats":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var seats = await sp.GetRequiredService<CarSeatService>().SearchAsync(req.String("query", 100, allowEmpty: true), ct);
                return Responses.Ok(new { total = seats.Count, carSeats = seats.Select(ToDto) });
            }
            case "carseatdetails":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var seat = await sp.GetRequiredService<CarSeatService>().DetailsAsync(req.Int("carSeatId"), ct);
                return Responses.Ok(new
                {
                    seat.Id, seat.Model, seat.Type, seat.Price, seat.MaxWeight, seat.Stock,
                    priceHistory = seat.PriceHistory.OrderBy(h => h.ChangedAt).Select(h => new { h.Price, changedAt = h.ChangedAt.ToString("s") })
                });
            }
            case "addcarseat":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var seat = await sp.GetRequiredService<CarSeatService>().AddAsync(
                    req.String("model", 100), req.String("type", 40), req.Decimal("price"), req.Decimal("maxWeight"), req.Int("stock"), ct);
                return Responses.Ok(ToDto(seat), "Автокрісло додано в асортимент.");
            }
            case "updatecarseat":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var seat = await sp.GetRequiredService<CarSeatService>().UpdateAsync(
                    req.Int("carSeatId"), req.String("model", 100), req.String("type", 40), req.Decimal("price"), req.Decimal("maxWeight"), ct);
                return Responses.Ok(ToDto(seat), "Інформацію про автокрісло оновлено.");
            }
            case "updatestock":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var seat = await sp.GetRequiredService<CarSeatService>().UpdateStockAsync(req.Int("carSeatId"), req.Int("quantity"), ct);
                return Responses.Ok(ToDto(seat), "Запаси автокрісла оновлено.");
            }
            case "comparecarseats":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var result = await sp.GetRequiredService<CarSeatService>().CompareAsync(
                    req.Int("firstId"), req.Int("secondId"), req.String("mode", 20), ct);
                return Responses.Ok(result);
            }
            case "addtocart":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var item = await sp.GetRequiredService<CartService>().AddToCartAsync(s.UserId, req.Int("carSeatId"), req.Int("quantity"), ct);
                return Responses.Ok(new { item.Id, item.CarSeatId, item.Quantity }, "Автокрісло додано в корзину.");
            }
            case "mycart":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var items = await sp.GetRequiredService<CartService>().MyCartAsync(s.UserId, ct);
                return Responses.Ok(new
                {
                    items = items.Select(x => new { x.Id, x.CarSeatId, model = x.CarSeat.Model, price = x.CarSeat.Price, x.Quantity }),
                    total = items.Sum(x => x.CarSeat.Price * x.Quantity)
                });
            }
            case "order":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var count = await sp.GetRequiredService<CartService>().OrderAsync(s.UserId, req.String("address", 200), ct);
                return Responses.Ok(new { itemsCount = count }, "Замовлення оформлено.");
            }

            default:
                throw new AppException("UNKNOWN_COMMAND", $"Невідома команда '{command}'.");
        }
    }

    private static object ToDto(CarSeat s) => new { s.Id, s.Model, s.Type, s.Price, s.MaxWeight, s.Stock };
}
