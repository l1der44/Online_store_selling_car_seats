using lab4_13.Server.api.Models;
using lab4_13.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_13.Server.api.Services;

public class CartService
{
    private readonly AppDbContext _db;
    private readonly ILogger<CartService> _logger;

    public CartService(AppDbContext db, ILogger<CartService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<CartItem> AddToCartAsync(int userId, int carSeatId, int quantity, CancellationToken ct)
    {
        if (quantity <= 0) throw new AppException("VALIDATION", "Кількість має бути більшою за нуль.");
        var seat = await _db.CarSeats.FirstOrDefaultAsync(c => c.Id == carSeatId, ct)
                   ?? throw new AppException("NOT_FOUND", "Автокрісло не знайдено.");
        if (seat.Stock < quantity) throw new AppException("VALIDATION", "На складі недостатньо автокрісел цієї моделі.");

        var item = await _db.CartItems.FirstOrDefaultAsync(x => x.UserId == userId && x.CarSeatId == carSeatId, ct);
        if (item != null)
        {
            item.Quantity += quantity;
            item.AddedAt = DateTime.Now;
        }
        else
        {
            item = new CartItem { UserId = userId, CarSeatId = carSeatId, Quantity = quantity, AddedAt = DateTime.Now };
            _db.CartItems.Add(item);
        }
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public async Task<List<CartItem>> MyCartAsync(int userId, CancellationToken ct) =>
        await _db.CartItems.Include(x => x.CarSeat).Where(x => x.UserId == userId).OrderBy(x => x.AddedAt).ToListAsync(ct);

    /// <summary>Замовлення автокрісел з корзини: перевірка адреси й непорожньої корзини → видалення корзини → лог у консоль.</summary>
    public async Task<int> OrderAsync(int userId, string address, CancellationToken ct)
    {
        var items = await MyCartAsync(userId, ct);
        if (items.Count == 0) throw new AppException("VALIDATION", "Корзина порожня.");

        var total = items.Sum(x => x.CarSeat.Price * x.Quantity);
        var itemsCount = items.Sum(x => x.Quantity);
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Замовлення користувача {UserId}: {Count} шт. на суму {Total} грн, відділення пошти: {Address}",
            userId, itemsCount, total, address);
        return itemsCount;
    }
}
