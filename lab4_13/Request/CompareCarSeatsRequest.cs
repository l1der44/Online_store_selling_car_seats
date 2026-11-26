using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Порівняння двох автокрісел»: команда comparecarseats.</summary>
public static class CompareCarSeatsRequest
{
    public static async Task<CompareResultDto> Send(int firstId, int secondId, string mode)
    {
        var data = await NetworkClient.SendAsync(new { command = "comparecarseats", token = AppSession.Token, firstId = firstId, secondId = secondId, mode = mode });
        return NetworkClient.Read<CompareResultDto>(data);
    }
}
