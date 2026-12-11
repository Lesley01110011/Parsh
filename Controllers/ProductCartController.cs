using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.Services;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Controllers;

[Authorize, AutoValidateAntiforgeryToken]
public class ProductCartController(ShoesContext db, CatalogService catalog) : Controller
{
    private long CurrentId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(long id)
    {
        var draft = DraftOrder.Read(HttpContext.Session, CurrentId);
        var details = await catalog.Details(id, draft?.Lines.Count > 0);
        return details == null ? NotFound() : View(details);
    }

    [HttpPost]
    public async Task<IActionResult> Add(long id, long stockItemId, long quantity)
    {
        var stock = await db.StockItems.AsNoTracking().SingleOrDefaultAsync(s => s.Id == stockItemId && s.ProductId == id);
        if (!ModelState.IsValid || stock == null || quantity < 1)
        {
            TempData["Warning"] = "Выберите доступный размер этой модели и введите целое количество от 1.";
            return RedirectToAction(nameof(Index), new { id });
        }
        var draft = DraftOrder.Start(HttpContext.Session, CurrentId);
        var line = draft.Lines.SingleOrDefault(l => l.StockItemId == stockItemId);
        var already = line?.Quantity ?? 0;
        // Повторное добавление того же размера объединяется с существующей позицией.
        if (already > stock.Quantity || quantity > stock.Quantity - already)
        {
            TempData["Warning"] = $"На складе доступно {stock.Quantity} пар этого размера, в корзине уже {already}. Уменьшите количество.";
            return RedirectToAction(nameof(Index), new { id });
        }
        if (line == null) draft.Lines.Add(new OrderLineInput { StockItemId = stockItemId, Quantity = quantity });
        else line.Quantity += quantity;
        DraftOrder.Write(HttpContext.Session, CurrentId, draft);
        TempData["Notice"] = "Товар добавлен в корзину. Продолжите выбор или перейдите в корзину для оформления заказа.";
        return RedirectToAction(nameof(Index), new { id });
    }
}
