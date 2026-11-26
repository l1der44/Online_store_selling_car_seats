using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Пошук усіх автокрісел»: команда searchcarseats.</summary>
public static class SearchCarSeatsRequest
{
    public static async Task<List<CarSeatDto>> Send(string query)
    {
        var data = await NetworkClient.SendAsync(new { command = "searchcarseats", token = AppSession.Token, query = query });
        return NetworkClient.Read<List<CarSeatDto>>(data.GetProperty("carSeats"));
    }
}
