using Microsoft.AspNetCore.Mvc;
using WebApplicationMVCShoes.Services;

namespace WebApplicationMVCShoes.Controllers;

public class ProductController(CatalogService catalog) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search, long? category, string? sort) =>
        View(User.Identity?.IsAuthenticated == true
            ? await catalog.Read(search, category, sort) : await catalog.Read());
}
