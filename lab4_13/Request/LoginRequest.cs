using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Авторизація»: команда login.</summary>
public static class LoginRequest
{
    public static async Task<LoginInfo> Send(string email, string password)
    {
        var data = await NetworkClient.SendAsync(new { command = "login", email = email, password = password });
        return NetworkClient.Read<LoginInfo>(data);
    }
}
