using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Перегляд інформації про автокрісло»: команда carseatdetails.</summary>
public static class CarSeatDetailsRequest
{
    public static async Task<CarSeatDetailsDto> Send(int carSeatId)
    {
        var data = await NetworkClient.SendAsync(new { command = "carseatdetails", token = AppSession.Token, carSeatId = carSeatId });
        return NetworkClient.Read<CarSeatDetailsDto>(data);
    }
}
