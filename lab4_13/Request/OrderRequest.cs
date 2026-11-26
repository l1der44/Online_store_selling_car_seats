using lab4_13.Entity;

namespace lab4_13.Request;

/// <summary>Сценарій «Замовлення автокрісел з корзини»: команда order.</summary>
public static class OrderRequest
{
    public static async Task<int> Send(string address)
    {
        var data = await NetworkClient.SendAsync(new { command = "order", token = AppSession.Token, address = address });
        return data.TryGetProperty("itemsCount", out var n) && n.TryGetInt32(out var count) ? count : 0;
    }
}
