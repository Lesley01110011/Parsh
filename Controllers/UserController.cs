using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Controllers;

[AutoValidateAntiforgeryToken]
public class UserController(ShoesContext db) : Controller
{
    [HttpGet]
    public IActionResult Index(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost]
    public async Task<IActionResult> Index(string? login, string? returnUrl)
    {
        login = login?.Trim();
        if (string.IsNullOrWhiteSpace(login) || login.Length > 50)
        {
            ModelState.AddModelError("", "Введите логин длиной до 50 символов.");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        var user = await db.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.Login == login);
        if (user == null)
        {
            TempData["Notice"] = "Логин не найден. Проверьте написание или зарегистрируйтесь как покупатель.";
            return RedirectToAction(nameof(Registration), new { login });
        }
        await SignIn(user);
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Denied() { Response.StatusCode = 403; return View("~/Views/Home/Error.cshtml", 403); }

    [HttpGet]
    public IActionResult Registration(string? login) => View(new RegistrationForm { Login = login ?? "" });

    [HttpPost]
    public async Task<IActionResult> Registration(RegistrationForm form)
    {
        form.Login = form.Login?.Trim() ?? "";
        if (form.Login.Length < 3 || form.Login.Length > 50)
            ModelState.AddModelError(nameof(form.Login), "После удаления пробелов логин должен содержать от 3 до 50 символов.");
        if (await db.Users.AnyAsync(u => u.Login == form.Login))
            ModelState.AddModelError(nameof(form.Login), "Этот логин уже зарегистрирован. Войдите или выберите другой логин.");
        if (!ModelState.IsValid) return View(form);
        var role = await db.Roles.SingleAsync(r => r.Name == ShopRoles.Customer);
        var user = new User { Login = form.Login, Role = role, FirstName = form.FirstName.Trim(),
            LastName = form.LastName.Trim(), MiddleName = form.MiddleName?.Trim() };
        db.Users.Add(user);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            ModelState.AddModelError(nameof(form.Login), "Этот логин уже занят. Выберите другой.");
            return View(form);
        }
        await SignIn(user);
        TempData["Notice"] = "Регистрация завершена. Теперь вы можете оформить заказ.";
        return RedirectToAction("Index", "Home");
    }

    private Task SignIn(User user)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{user.LastName} {user.FirstName} {user.MiddleName}".TrimEnd()),
            new Claim(ClaimTypes.Role, user.Role.Name) };
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        return HttpContext.SignInAsync(scheme, new ClaimsPrincipal(new ClaimsIdentity(claims, scheme)));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
