namespace lab4_13.Infrastructure;

/// <summary>Помилка сценарію з кодом і зрозумілим українським повідомленням (те саме, що повертає сервер).</summary>
public class ApiException : Exception
{
    public string Code { get; }

    public ApiException(string code, string message) : base(message)
    {
        Code = code;
    }
}
