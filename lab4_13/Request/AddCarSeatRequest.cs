using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Додавання автокрісла в асортимент»: команда addcarseat.</summary>
public static class AddCarSeatRequest
{
    public static async Task<CarSeatDto> Send(string model, string type, decimal price, decimal maxWeight, int stock)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "addcarseat", token = AppSession.Token, model = model, type = type, price = price, maxWeight = maxWeight, stock = stock
        });
        return NetworkClient.Read<CarSeatDto>(data);
    }
}
