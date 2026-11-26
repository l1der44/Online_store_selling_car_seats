using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Оновлення інформації про автокрісло»: команда updatecarseat.</summary>
public static class UpdateCarSeatRequest
{
    public static async Task<CarSeatDto> Send(int carSeatId, string model, string type, decimal price, decimal maxWeight)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "updatecarseat", token = AppSession.Token, carSeatId = carSeatId, model = model, type = type, price = price, maxWeight = maxWeight
        });
        return NetworkClient.Read<CarSeatDto>(data);
    }
}
