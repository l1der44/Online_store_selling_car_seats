using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Додавання автокрісла в корзину»: команда addtocart.</summary>
public static class AddToCartRequest
{
    public static async Task<CartItemDto> Send(int carSeatId, int quantity)
    {
        var data = await NetworkClient.SendAsync(new { command = "addtocart", token = AppSession.Token, carSeatId = carSeatId, quantity = quantity });
        return NetworkClient.Read<CartItemDto>(data);
    }
}
