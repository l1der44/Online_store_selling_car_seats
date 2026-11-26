namespace lab4_13.Server.api.Models;

public class CartItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CarSeatId { get; set; }
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; }

    public CarSeat CarSeat { get; set; } = null!;
}
