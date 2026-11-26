namespace lab4_13.Server.api.Protocol;

/// <summary>Очікувана (бізнес/валідаційна) помилка: код + повідомлення українською, яке побачить користувач.</summary>
public class AppException : Exception
{
    public string Code { get; }

    public AppException(string code, string message) : base(message)
    {
        Code = code;
    }
}
