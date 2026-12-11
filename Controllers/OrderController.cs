using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.Services;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Controllers;

[Authorize, AutoValidateAntiforgeryToken, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class OrderController(ShoesContext db, CatalogService catalog) : Controller
{
    private long CurrentId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool Staff => User.IsInRole(ShopRoles.Manager) || User.IsInRole(ShopRoles.Admin);
    private IQueryable<Order> FullOrders => db.Orders.Include(o => o.User)
        .Include(o => o.OrderItems).ThenInclude(i => i.StockItem).ThenInclude(s => s.Product).ThenInclude(p => p.Manufacturer)
        .Include(o => o.OrderItems).ThenInclude(i => i.StockItem).ThenInclude(s => s.Size);

    [HttpGet]
    public async Task<IActionResult> Index() => View(await FullOrders.AsNoTracking()
        .Where(o => Staff || o.UserId == CurrentId)
        .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Details(long id)
    {
        var order = await FullOrders.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return Staff || order.UserId == CurrentId ? View(order) : Forbid();
    }

    [HttpGet]
    public IActionResult Start() => RedirectToAction("Index", "Product");

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var form = DraftOrder.Start(HttpContext.Session, CurrentId);
        return await Editor(form, null);
    }

    [HttpPost]
    public IActionResult CancelDraft()
    {
        DraftOrder.Clear(HttpContext.Session, CurrentId);
        TempData["Notice"] = "Корзина очищена. Остатки товаров не изменились.";
        return RedirectToAction("Index", "Product");
    }

    [HttpPost]
    public async Task<IActionResult> SaveDraft(OrderForm form)
    {
        if (!Guid.TryParseExact(form.Token, "N", out _) ||
            DraftOrder.Read(HttpContext.Session, CurrentId)?.Token != form.Token)
        {
            TempData["Warning"] = "Содержимое корзины устарело или было очищено. Откройте корзину заново.";
            return RedirectToAction(nameof(Create));
        }
        if (!Staff) form.CustomerId = CurrentId;
        if (!await db.Users.AnyAsync(u => u.Id == form.CustomerId))
            ModelState.AddModelError("", "Выберите клиента из списка.");
        if (form.Lines.Any(l => l.Quantity < 1 || l.StockItemId < 1) ||
            form.Lines.GroupBy(l => l.StockItemId).Any(g => g.Count() > 1))
            ModelState.AddModelError("", "Укажите разные товарные позиции и положительное количество.");
        CheckDraftPositions(form, DraftOrder.Read(HttpContext.Session, CurrentId)!);
        var stocks = await db.StockItems.AsNoTracking().ToDictionaryAsync(s => s.Id);
        foreach (var line in form.Lines)
            if (!stocks.TryGetValue(line.StockItemId, out var stock) || line.Quantity > stock.Quantity)
                ModelState.AddModelError("", "Остаток изменился. Уменьшите количество или удалите позицию.");
        if (!ModelState.IsValid) return await Editor(form, null);
        DraftOrder.Write(HttpContext.Session, CurrentId, form);
        return RedirectToAction("Index", "Product");
    }

    [HttpGet, Authorize(Roles = ShopRoles.Admin)]
    public async Task<IActionResult> Edit(long id)
    {
        var order = await FullOrders.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return await Editor(new OrderForm {
            CustomerId = order.UserId, Version = VersionOf(order), OrderDate = order.OrderDate,
            Lines = order.OrderItems.Select(i => new OrderLineInput { StockItemId = i.StockItemId, Quantity = i.Quantity }).ToList()
        }, order);
    }

    private static string VersionOf(Order order)
    {
        // Отпечаток состава предотвращает перезапись изменений, сделанных в другой вкладке.
        var lines = order.OrderItems.OrderBy(i => i.StockItemId)
            .Select(i => FormattableString.Invariant($"{i.StockItemId}/{i.Quantity}/{i.UnitPrice:G29}"));
        var value = $"{order.Id}|{order.UserId}|{order.OrderDate}|" + string.Join("|", lines);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }

    private void CheckDraftPositions(OrderForm form, OrderForm draft)
    {
        // В корзину попадают только размеры, выбранные на странице товара.
        var selectedIds = draft.Lines.Select(l => l.StockItemId).ToHashSet();
        if (form.Lines.Any(l => !selectedIds.Contains(l.StockItemId)))
            ModelState.AddModelError("", "Выберите новые позиции в каталоге и добавьте их через карточку товара.");
    }

    private async Task<IActionResult> Editor(OrderForm form, Order? order)
    {
        var ordered = await catalog.OrderedLastMonth(catalog.Today);
        var stocks = await db.StockItems.AsNoTracking().Include(s => s.Product).ThenInclude(p => p.Manufacturer).Include(s => s.Size)
            .OrderBy(s => s.Product.Name).ThenBy(s => s.Size.Value).ToListAsync();
        var old = order?.OrderItems.ToDictionary(i => i.StockItemId) ?? new();
        form.OrderId = order?.Id;
        if (order != null) form.Token = "";
        form.Choices = stocks.Select(s => {
            var line = old.GetValueOrDefault(s.Id);
            return new Choice(s.Id, $"{s.Product.Name} | {s.Product.Manufacturer.Name} · размер {s.Size.Value}",
                s.Quantity + (line?.Quantity ?? 0), line?.UnitPrice ?? CatalogService.Price(s.Product, ordered));
        }).Where(c => c.Available > 0 || form.Lines.Any(l => l.StockItemId == c.Id)).ToList();
        if (Staff) form.Customers = await db.Users.AsNoTracking().OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync();
        if (order != null && !form.Lines.Any()) form.Lines.Add(new() { Quantity = 1 });
        return View("Editor", form);
    }

    [HttpPost]
    public Task<IActionResult> Create(OrderForm form) => Save(null, form);

    [HttpPost, Authorize(Roles = ShopRoles.Admin)]
    public Task<IActionResult> Edit(long id, OrderForm form) => Save(id, form);

    private async Task<IActionResult> Save(long? id, OrderForm form)
    {
        // SQLite начинает транзакцию записи до чтения остатков; другой заказ дождётся её завершения.
        await using var tx = await db.Database.BeginTransactionAsync();
        Order? order = null;
        if (id.HasValue)
        {
            order = await FullOrders.SingleOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();
            if (form.Version != VersionOf(order)) return Stale(order.Id);
            if (!DateOnly.TryParseExact(form.OrderDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _))
                ModelState.AddModelError(nameof(form.OrderDate), "Укажите действительную дату заказа.");
        }
        else
        {
            if (!Guid.TryParseExact(form.Token, "N", out _)) return BadRequest();
            var receipt = await db.Database.SqlQuery<long?>(
                $"SELECT order_id AS Value FROM order_receipts WHERE token = {form.Token} AND creator_id = {CurrentId}"
            ).ToListAsync();
            if (receipt.Count > 0)
                return receipt[0].HasValue ? RedirectToAction(nameof(Details), new { id = receipt[0] }) : NotFound();
            var draft = DraftOrder.Read(HttpContext.Session, CurrentId);
            if (draft == null || draft.Token != form.Token)
            {
                TempData["Warning"] = "Содержимое корзины устарело или было очищено. Откройте корзину заново.";
                return RedirectToAction(nameof(Create));
            }
            CheckDraftPositions(form, draft);
        }

        if (!Staff) form.CustomerId = CurrentId;
        if (!await db.Users.AnyAsync(u => u.Id == form.CustomerId))
            ModelState.AddModelError("", "Выберите клиента из списка.");
        if (!form.Lines.Any() || form.Lines.Any(l => l.Quantity < 1 || l.StockItemId < 1))
            ModelState.AddModelError("", "Выберите модель и размер для каждой позиции. Количество должно быть целым числом от 1.");
        if (form.Lines.GroupBy(l => l.StockItemId).Any(g => g.Count() > 1))
            ModelState.AddModelError("", "Один размер модели указан дважды. Объедините пары в одну позицию.");
        var stocks = await db.StockItems.Include(s => s.Product).Include(s => s.Size).ToDictionaryAsync(s => s.Id);
        var original = order?.OrderItems.ToDictionary(i => i.StockItemId) ?? new();
        foreach (var line in form.Lines)
        {
            if (!stocks.TryGetValue(line.StockItemId, out var stock))
            {
                ModelState.AddModelError("", "Товарная позиция отсутствует. Выберите доступную модель и размер.");
                continue;
            }
            var available = stock.Quantity + (original.GetValueOrDefault(stock.Id)?.Quantity ?? 0);
            if (line.Quantity > available)
                ModelState.AddModelError("", $"{stock.Product.Name}, размер {stock.Size.Value} — доступно {available} пар. Уменьшите количество или удалите позицию.");
        }
        if (!ModelState.IsValid)
        {
            await tx.RollbackAsync();
            return await Editor(form, order);
        }

        var today = catalog.Today;
        var ordered = await catalog.OrderedLastMonth(today);
        if (order == null)
        {
            order = new Order { OrderDate = today.ToString("yyyy-MM-dd") };
            db.Orders.Add(order);
        }
        if (id.HasValue) order.OrderDate = form.OrderDate!;
        order.UserId = form.CustomerId;
        foreach (var previous in original.Values) stocks[previous.StockItemId].Quantity += previous.Quantity;
        foreach (var input in form.Lines)
        {
            var stock = stocks[input.StockItemId];
            if (!original.Remove(stock.Id, out var line))
            {
                line = new OrderItem { StockItemId = stock.Id, UnitPrice = CatalogService.Price(stock.Product, ordered) };
                order.OrderItems.Add(line);
            }
            line.Quantity = input.Quantity;
            stock.Quantity -= input.Quantity;
        }
        db.OrderItems.RemoveRange(original.Values);
        await db.SaveChangesAsync();
        if (!id.HasValue)
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO order_receipts(token, creator_id, order_id) VALUES ({form.Token}, {CurrentId}, {order.Id})");
        await tx.CommitAsync();
        if (!id.HasValue) DraftOrder.Clear(HttpContext.Session, CurrentId);
        TempData["Notice"] = id.HasValue ? "Изменения заказа сохранены." : "Заказ оформлен.";
        return id.HasValue ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Details), new { id = order.Id });
    }

    private IActionResult Stale(long id)
    {
        TempData["Warning"] = "Заказ уже изменился. Проверьте актуальный состав перед повторным действием.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet, Authorize(Roles = ShopRoles.Staff)]
    public async Task<IActionResult> Delete(long id)
    {
        var order = await FullOrders.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        ViewBag.Version = VersionOf(order);
        return View(order);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = ShopRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(long id, string version)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var order = await FullOrders.SingleOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        if (version != VersionOf(order)) return Stale(id);
        foreach (var line in order.OrderItems) line.StockItem.Quantity += line.Quantity;
        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        TempData["Notice"] = "Заказ удалён. Пары возвращены в доступный остаток.";
        return RedirectToAction(nameof(Index));
    }
}
