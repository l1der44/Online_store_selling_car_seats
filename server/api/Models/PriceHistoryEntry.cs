namespace lab4_13.Server.api.Models;

public class PriceHistoryEntry
{
    public int Id { get; set; }
    public int CarSeatId { get; set; }
    public decimal Price { get; set; }
    public DateTime ChangedAt { get; set; }

    public CarSeat CarSeat { get; set; } = null!;
}
