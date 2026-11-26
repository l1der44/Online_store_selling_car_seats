namespace lab4_13.Server.api.Models;

public class CarSeat
{
    public int Id { get; set; }
    public string Model { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Price { get; set; }
    public decimal MaxWeight { get; set; }
    public int Stock { get; set; }

    public List<PriceHistoryEntry> PriceHistory { get; set; } = new();
}
