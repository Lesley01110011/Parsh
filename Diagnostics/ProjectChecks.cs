using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Data;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Diagnostics;

public static class ProjectChecks
{
    public static void Run(ShoesContext db)
    {
        Console.WriteLine("--- Диагностика подключения и моделей ---");
        if (!db.Database.CanConnect())
        {
            Console.WriteLine("[FAIL] Нет подключения к shoes.db");
            return;
        }
        Console.WriteLine("[PASS] Подключение SQLite");
        var counts = new (string Name, long Count)[]
        {
            ("roles", db.Roles.LongCount()), ("users", db.Users.LongCount()),
            ("categories", db.Categories.LongCount()), ("subcategories", db.Subcategories.LongCount()),
            ("manufacturers", db.Manufacturers.LongCount()), ("products", db.Products.LongCount()),
            ("sizes", db.Sizes.LongCount()), ("stock_items", db.StockItems.LongCount()),
            ("orders", db.Orders.LongCount()), ("order_items", db.OrderItems.LongCount())
        };
        foreach (var (name, count) in counts) Console.WriteLine($"{name,-16} | {count,4}");
        var rows = StockQueries.Read(db).ToList();
        Console.WriteLine($"ViewModel: {rows.Count} позиций, {rows.Sum(r => r.Quantity)} пар");
        var tests = new (string Name, object Model, bool Expected)[]
        {
            ("Допустимый диапазон", new StockRangeInput { Minimum = 1, Maximum = 5 }, true),
            ("Нарушение диапазона (самовалидация)", new StockRangeInput { Minimum = 5, Maximum = 2 }, false),
            ("Отрицательный остаток", new StockRangeInput { Minimum = -1 }, false),
            ("Короткое название", new StockRangeInput { Label = "а" }, false),
            ("Пустое название", new StockRangeInput { Label = "" }, false),
            ("Некорректная модель товара", new Product { Price = -1 }, false),
            ("Корректная модель товара", new Product { Name = "Тест", Image = "test.png", Price = 100 }, true)
        };
        int passed = 0;
        foreach (var test in tests)
        {
            var errors = new List<ValidationResult>();
            bool actual = Validator.TryValidateObject(test.Model, new ValidationContext(test.Model), errors, true);
            bool ok = actual == test.Expected;
            if (ok) passed++;
            Console.WriteLine($"[{(ok ? "PASS" : "FAIL")}] {test.Name}; valid={actual}");
            foreach (var error in errors) Console.WriteLine($"    {error.ErrorMessage}");
        }
        Console.WriteLine($"Итог проверок валидации: {passed}/{tests.Length}");
    }
}
