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

    private IQueryable<Product> WithDetails() => db.Products.AsNoTracking()
        .Include(p => p.Manufacturer).Include(p => p.Subcategory).ThenInclude(s => s.Category)
        .Include(p => p.StockItems).ThenInclude(s => s.Size);

    private ProductCart ToCard(Product p, HashSet<long> ordered) => new(
        p.Id, p.Subcategory.Category.Name, p.Subcategory.Name, p.Name, ImagePath(p),
        p.Manufacturer.Name, p.Description, p.Composition, p.Price, Price(p, ordered),
        p.StockItems.Sum(s => s.Quantity));

    public async Task<CatalogPage> Read(string? search = null, long? category = null,
        string? sort = null, long? subcategory = null)
    {
        var categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        var subcategories = await db.Subcategories.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
        if (!categories.Any(c => c.Id == category)) category = null;
        if (!subcategories.Any(s => s.Id == subcategory && (!category.HasValue || s.CategoryId == category)))
            subcategory = null;
        if (sort is not ("asc" or "desc" or "name")) sort = null;
        var query = WithDetails();
        if (category.HasValue) query = query.Where(p => p.Subcategory.CategoryId == category.Value);
        if (subcategory.HasValue) query = query.Where(p => p.SubcategoryId == subcategory.Value);
        var products = await query.OrderBy(p => p.Id).ToListAsync();
        var ordered = await OrderedLastMonth(Today);
        var cards = new List<ProductCart>();
        // Поиск выполняется после загрузки: SQLite NOCASE не учитывает регистр кириллицы.
        foreach (var product in products)
            if (Matches(product, search)) cards.Add(ToCard(product, ordered));
        var sorted = sort switch
        {
            "asc" => cards.OrderBy(c => c.FinalPrice).ThenBy(c => c.Id).ToList(),
            "desc" => cards.OrderByDescending(c => c.FinalPrice).ThenBy(c => c.Id).ToList(),
            "name" => cards.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            _ => cards
        };
        return new CatalogPage(sorted, categories, subcategories, search, category, subcategory, sort);
    }

    private static bool Matches(Product p, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return true;
        var term = search.Trim();
        return p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            (p.Description?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    public async Task<ProductDetails?> Details(long id, bool hasDraft)
    {
        var product = await WithDetails().SingleOrDefaultAsync(p => p.Id == id);
        if (product is null) return null;
        var ordered = await OrderedLastMonth(Today);
        var sizes = product.StockItems.OrderBy(s => s.Size.Value)
            .Select(s => new ProductSize(s.Id, s.Size.Value, s.Quantity)).ToList();
        return new ProductDetails(ToCard(product, ordered), sizes, hasDraft);
    }

    private string ImagePath(Product p)
    {
        var name = Path.GetFileName(p.Image?.Replace('\\', '/') ?? "");
        var path = "images/shoes/" + name;
        return !string.IsNullOrWhiteSpace(name) && environment.WebRootFileProvider.GetFileInfo(path).Exists
            ? path : "images/shoes/picture.png";
    }
}
