using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Data;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = ShopRoles.Admin)]
public sealed class DiagnosticsController(ShoesContext db) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index() => Show(new StockRangeInput(), false);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Index([Bind(Prefix = "Input")] StockRangeInput input) => Show(input, true);

    private async Task<IActionResult> Show(StockRangeInput input, bool submitted)
    {
        var connected = await db.Database.CanConnectAsync();
        var valid = ModelState.IsValid;
        var rows = new List<CatalogRow>();
        if (connected && (!submitted || valid))
        {
            var query = submitted
                ? StockQueries.Read(db, input.Minimum, input.Maximum)
                : StockQueries.Read(db);
            rows = await query.ToListAsync();
        }
        return View("Index", new DiagnosticsPage(input, rows, submitted, valid, connected));
    }
}
