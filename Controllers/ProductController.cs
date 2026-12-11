using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplicationMVCShoes.Services;

namespace WebApplicationMVCShoes.Controllers;

public class ProductController(CatalogService catalog) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? search, long? category, string? sort, long? subcategory) =>
        View(User.Identity?.IsAuthenticated == true
            ? await catalog.Read(search, category, sort, subcategory) : await catalog.Read());

    // Частичное представление обновляет только список, не сбрасывая поля фильтра.
    [Authorize, HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Results(string? search, long? category, string? sort, long? subcategory) =>
        PartialView("_CatalogResults", await catalog.Read(search, category, sort, subcategory));
}
