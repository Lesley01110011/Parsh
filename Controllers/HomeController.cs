using Microsoft.AspNetCore.Mvc;
using WebApplicationMVCShoes.ViewModels;
namespace WebApplicationMVCShoes.Controllers;
public class HomeController(WebApplicationMVCShoes.Services.CatalogService catalog) : Controller
{
    public async Task<IActionResult> Index() => View(await catalog.Read());
    public IActionResult Error(int? code) => View(code ?? 500);
}
