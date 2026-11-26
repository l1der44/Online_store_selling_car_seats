namespace lab4_13.Entity;

public class LoginInfo
{
    public int UserId { get; set; }
    public string Email { get; set; } = "";
    public string Token { get; set; } = "";
}

public class CarSeatDto
{
    public int Id { get; set; }
    public string Model { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Price { get; set; }
    public decimal MaxWeight { get; set; }
    public int Stock { get; set; }
}

public class PriceHistoryEntryDto
{
    public decimal Price { get; set; }
    public string ChangedAt { get; set; } = "";
}

public class CarSeatDetailsDto : CarSeatDto
{
    public List<PriceHistoryEntryDto> PriceHistory { get; set; } = new();
}

public class CompareDifferenceDto
{
    public string Field { get; set; } = "";
    public string First { get; set; } = "";
    public string Second { get; set; } = "";
}

public class CompareResultDto
{
    public string Mode { get; set; } = "";
    public List<CompareDifferenceDto> Differences { get; set; } = new();
    public CarSeatDto? First { get; set; }
    public CarSeatDto? Second { get; set; }
}

public class CartItemDto
{
    public int Id { get; set; }
    public int CarSeatId { get; set; }
    public string Model { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
