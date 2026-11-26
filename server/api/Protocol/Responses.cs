using System.Text.Encodings.Web;
using System.Text.Json;

namespace lab4_13.Server.api.Protocol;

/// <summary>Формат відповіді: {"success":bool,"code":"...","message":"...","data":{...}}.</summary>
public static class Responses
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Ok(object? data = null, string message = "")
    {
        return JsonSerializer.Serialize(new { success = true, code = "OK", message, data }, Options);
    }

    public static string Fail(string code, string message)
    {
        return JsonSerializer.Serialize(new { success = false, code, message }, Options);
    }
}
