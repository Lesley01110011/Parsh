using Microsoft.AspNetCore.Mvc;
using WebApplicationMVCShoes.ViewModels;
namespace WebApplicationMVCShoes.Controllers;
public class HomeController(WebApplicationMVCShoes.Services.CatalogService catalog) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? search, long? category, string? sort, long? subcategory) =>
        View(User.Identity?.IsAuthenticated == true
            ? await catalog.Read(search, category, sort, subcategory) : await catalog.Read());
    public IActionResult Error(int? code) => View(code ?? 500);
}
