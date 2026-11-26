using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Оновлення запасів автокрісел»: команда updatestock.</summary>
public static class UpdateStockRequest
{
    public static async Task<CarSeatDto> Send(int carSeatId, int quantity)
    {
        var data = await NetworkClient.SendAsync(new { command = "updatestock", token = AppSession.Token, carSeatId = carSeatId, quantity = quantity });
        return NetworkClient.Read<CarSeatDto>(data);
    }
}
