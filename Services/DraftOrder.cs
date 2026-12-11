using System.Text.Json;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Services;

// Черновик хранится в сессии, отдельно для каждого пользователя; БД не изменяется.
public static class DraftOrder
{
    private static string Key(long userId) => $"draft-order:{userId}";
    public static OrderForm? Read(ISession session, long userId)
    {
        var json = session.GetString(Key(userId));
        return json == null ? null : JsonSerializer.Deserialize<OrderForm>(json);
    }
    public static void Write(ISession session, long userId, OrderForm form) =>
        session.SetString(Key(userId), JsonSerializer.Serialize(new OrderForm {
            CustomerId = form.CustomerId, Token = form.Token,
            Lines = form.Lines.Select(l => new OrderLineInput { StockItemId = l.StockItemId, Quantity = l.Quantity }).ToList()
        }));
    public static OrderForm Start(ISession session, long userId)
    {
        var form = Read(session, userId);
        if (form != null) return form;
        form = new OrderForm { CustomerId = userId, Token = Guid.NewGuid().ToString("N") };
        Write(session, userId, form);
        return form;
    }
    public static void Clear(ISession session, long userId) => session.Remove(Key(userId));
}
