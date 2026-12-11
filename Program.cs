using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.Services;

var builder = WebApplication.CreateBuilder(args);
var connection = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("DefaultConnection"));
connection.DataSource = Path.Combine(builder.Environment.ContentRootPath, connection.DataSource);
connection.ForeignKeys = true;
builder.Services.AddDbContext<ShoesContext>(options => options.UseSqlite(connection.ToString()));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<CatalogService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => { options.LoginPath = "/User/Index"; options.AccessDeniedPath = "/User/Denied"; });
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, _) =>
        "Проверьте значение поля. Для количества пар введите целое положительное число.");
});
var app = builder.Build();
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");
app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions {
    RequestPath = "/Images",
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(app.Environment.WebRootPath, "images", "shoes"))
});
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoesContext>();
    // Квитанция сохраняется в одной транзакции с заказом и защищает от повторной отправки формы.
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS order_receipts (
            token TEXT NOT NULL, creator_id INTEGER NOT NULL REFERENCES users(id),
            order_id INTEGER REFERENCES orders(id) ON DELETE SET NULL, PRIMARY KEY (creator_id, token))
        """);
    WebApplicationMVCShoes.Diagnostics.ProjectChecks.Run(db);
}
app.Run();
