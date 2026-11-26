using lab4_13.Server.api.Models;
using lab4_13.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_13.Server.api.Services;

public class CarSeatService
{
    public static readonly string[] Types = { "Група 0+", "Група 1", "Група 2", "Група 3", "Група 0+/1/2/3" };

    private readonly AppDbContext _db;

    public CarSeatService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Пошук усіх автокрісел; порожній query повертає весь асортимент.</summary>
    public async Task<List<CarSeat>> SearchAsync(string query, CancellationToken ct)
    {
        var q = _db.CarSeats.AsQueryable();
        if (query.Length > 0)
        {
            var all = await q.ToListAsync(ct); // SQLite LIKE не розрізняє кирилицю – фільтруємо в пам'яті
            return all.Where(c => c.Model.Contains(query, StringComparison.OrdinalIgnoreCase)).OrderBy(c => c.Model).ToList();
        }
        return await q.OrderBy(c => c.Model).ToListAsync(ct);
    }

    public async Task<CarSeat> DetailsAsync(int id, CancellationToken ct)
    {
        var seat = await _db.CarSeats.Include(c => c.PriceHistory).FirstOrDefaultAsync(c => c.Id == id, ct);
        if (seat == null) throw new AppException("NOT_FOUND", "Автокрісло не знайдено.");
        return seat;
    }

    public async Task<CarSeat> AddAsync(string model, string type, decimal price, decimal maxWeight, int stock, CancellationToken ct)
    {
        ValidateFields(type, price, maxWeight, stock);
        var modelLower = model.ToLowerInvariant();
        if (await _db.CarSeats.AnyAsync(c => c.Model.ToLower() == modelLower, ct))
            throw new AppException("CONFLICT", "Автокрісло з такою моделлю вже існує.");

        var seat = new CarSeat { Model = model, Type = type, Price = price, MaxWeight = maxWeight, Stock = stock };
        _db.CarSeats.Add(seat);
        seat.PriceHistory.Add(new PriceHistoryEntry { CarSeat = seat, Price = price, ChangedAt = DateTime.Now });
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new AppException("CONFLICT", "Автокрісло з такою моделлю вже існує.");
        }
        return seat;
    }

    public async Task<CarSeat> UpdateAsync(int id, string model, string type, decimal price, decimal maxWeight, CancellationToken ct)
    {
        ValidateFields(type, price, maxWeight, 0, checkStock: false);
        var seat = await _db.CarSeats.FirstOrDefaultAsync(c => c.Id == id, ct)
                   ?? throw new AppException("NOT_FOUND", "Автокрісло не знайдено.");

        var modelLower = model.ToLowerInvariant();
        if (await _db.CarSeats.AnyAsync(c => c.Id != id && c.Model.ToLower() == modelLower, ct))
            throw new AppException("CONFLICT", "Автокрісло з такою моделлю вже існує.");

        seat.Model = model;
        seat.Type = type;
        if (seat.Price != price)
        {
            seat.Price = price;
            _db.PriceHistory.Add(new PriceHistoryEntry { CarSeatId = seat.Id, Price = price, ChangedAt = DateTime.Now });
        }
        seat.MaxWeight = maxWeight;
        await _db.SaveChangesAsync(ct);
        return seat;
    }

    public async Task<CarSeat> UpdateStockAsync(int id, int quantity, CancellationToken ct)
    {
        if (quantity < 0) throw new AppException("VALIDATION", "Кількість не може бути від'ємною.");
        var seat = await _db.CarSeats.FirstOrDefaultAsync(c => c.Id == id, ct)
                   ?? throw new AppException("NOT_FOUND", "Автокрісло не знайдено.");
        seat.Stock = quantity;
        await _db.SaveChangesAsync(ct);
        return seat;
    }

    /// <summary>Порівняння двох автокрісел: "differences" – лише відмінні поля, "full" – усі дані обох.</summary>
    public async Task<object> CompareAsync(int firstId, int secondId, string mode, CancellationToken ct)
    {
        if (firstId == secondId) throw new AppException("VALIDATION", "Оберіть два різні автокрісла для порівняння.");
        var first = await DetailsAsync(firstId, ct);
        var second = await DetailsAsync(secondId, ct);

        if (mode == "differences")
        {
            var diff = new List<object>();
            if (first.Type != second.Type) diff.Add(new { field = "Тип", first = first.Type, second = second.Type });
            if (first.Price != second.Price) diff.Add(new { field = "Ціна", first = first.Price.ToString(), second = second.Price.ToString() });
            if (first.MaxWeight != second.MaxWeight) diff.Add(new { field = "Максимальна вага", first = first.MaxWeight.ToString(), second = second.MaxWeight.ToString() });
            if (first.Stock != second.Stock) diff.Add(new { field = "Кількість на складі", first = first.Stock.ToString(), second = second.Stock.ToString() });
            return new { mode, differences = diff };
        }
        return new
        {
            mode,
            first = new { first.Id, first.Model, first.Type, first.Price, first.MaxWeight, first.Stock },
            second = new { second.Id, second.Model, second.Type, second.Price, second.MaxWeight, second.Stock }
        };
    }

    private static void ValidateFields(string type, decimal price, decimal maxWeight, int stock, bool checkStock = true)
    {
        if (!Types.Contains(type)) throw new AppException("VALIDATION", $"Тип автокрісла має бути одним з: {string.Join(", ", Types)}.");
        if (price <= 0) throw new AppException("VALIDATION", "Ціна має бути більшою за нуль.");
        if (maxWeight <= 0) throw new AppException("VALIDATION", "Максимальна вага має бути більшою за нуль.");
        if (checkStock && stock < 0) throw new AppException("VALIDATION", "Кількість не може бути від'ємною.");
    }
}
