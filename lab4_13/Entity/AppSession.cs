namespace lab4_13.Entity;

/// <summary>Поточна сесія користувача (токен, отриманий від сервера після входу).</summary>
public static class AppSession
{
    public static int UserId { get; private set; }
    public static string Email { get; private set; } = "";
    public static string Token { get; private set; } = "";
    public static bool IsLoggedIn => Token.Length > 0;

    public static void Start(LoginInfo info)
    {
        UserId = info.UserId;
        Email = info.Email;
        Token = info.Token;
    }

    public static void Clear()
    {
        UserId = 0;
        Email = "";
        Token = "";
    }
}
