namespace lab4_13.Request;

/// <summary>Сценарій «Реєстрація»: команда register.</summary>
public static class RegisterRequest
{
    public static async Task<int> Send(string email, string password)
    {
        var data = await NetworkClient.SendAsync(new { command = "register", email = email, password = password });
        return data.TryGetProperty("userId", out var id) && id.TryGetInt32(out var n) ? n : 0;
    }
}
