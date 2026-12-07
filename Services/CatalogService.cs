using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Services;

public class CatalogService(ShoesContext db, IWebHostEnvironment environment, TimeProvider clock)
{
    public DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<HashSet<long>> OrderedLastMonth(DateOnly today)
    {
        var (from, until) = DiscountPolicy.PreviousMonth(today);
        // Параметризованный SQL использует полуоткрытый интервал дат; формат БД YYYY-MM-DD.
        var ids = await db.Database.SqlQuery<long>($"""
            SELECT DISTINCT s.product_id AS Value
            FROM order_items i
            JOIN orders o ON i.order_id = o.id
            JOIN stock_items s ON i.stock_item_id = s.id
            WHERE o.order_date >= {from} AND o.order_date < {until}
            """).ToListAsync();
        return ids.ToHashSet();
    }

    public static decimal Price(Product product, HashSet<long> ordered)
        => DiscountPolicy.Calculate(product.Price, ordered.Contains(product.Id));

    public async Task<CatalogPage> Read(string? search = null, long? category = null, string? sort = null)
    {
        var ordered = await OrderedLastMonth(Today);
        var query = db.Products.AsNoTracking().Include(p => p.Manufacturer)
            .Include(p => p.Subcategory).ThenInclude(s => s.Category).Include(p => p.StockItems).AsQueryable();
        if (category.HasValue) query = query.Where(p => p.Subcategory.CategoryId == category.Value);
        var products = await query.OrderBy(p => p.Id).ToListAsync();
        var cards = new List<ProductCard>();
        foreach (var product in products)
        {
            if (!Matches(product, search)) continue;
            cards.Add(new ProductCard(product, ImagePath(product), product.StockItems.Sum(s => s.Quantity), Price(product, ordered)));
        }
        var sorted = sort switch
        {
            "asc" => cards.OrderBy(c => c.Price).ThenBy(c => c.Product.Id).ToList(),
            "desc" => cards.OrderByDescending(c => c.Price).ThenBy(c => c.Product.Id).ToList(),
            "name" => cards.OrderBy(c => c.Product.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            _ => cards
        };
        var categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return new CatalogPage(sorted, categories, search, category, sort);
    }

    private static bool Matches(Product p, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return true;
        var fields = new[] { p.Name, p.Manufacturer.Name, p.Composition, p.Subcategory.Name, p.Subcategory.Category.Name };
        return fields.Any(f => f?.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) == true);
    }

    private string ImagePath(Product p)
    {
        var name = Path.GetFileName(p.Image?.Replace('\\', '/') ?? "");
        var path = "images/shoes/" + name;
        return !string.IsNullOrWhiteSpace(name) && environment.WebRootFileProvider.GetFileInfo(path).Exists
            ? path : "images/shoes/picture.png";
    }
}
