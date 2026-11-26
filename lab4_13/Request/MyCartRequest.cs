using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Перегляд вмісту корзини (службовий сценарій без окремої діаграми).</summary>
public static class MyCartRequest
{
    public static async Task<List<CartItemDto>> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "mycart", token = AppSession.Token });
        return NetworkClient.Read<List<CartItemDto>>(data.GetProperty("items"));
    }
}
