using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using WebApplicationMVCShoes.ViewModels;

namespace WebApplicationMVCShoes.Data;

public static class StockQueries
{
    public static IQueryable<CatalogRow> Read(ShoesContext db, int? minimum = null, int? maximum = null)
    {
        var stock = db.StockItems.AsNoTracking();
        if (minimum.HasValue) stock = stock.Where(s => s.Quantity >= minimum.Value);
        if (maximum.HasValue) stock = stock.Where(s => s.Quantity <= maximum.Value);
        return stock.OrderBy(s => s.Id)
            .Select(s => new CatalogRow(s.Id, s.Product.Name, s.Product.Image,
                s.Product.Subcategory.Category.Name, s.Product.Manufacturer.Name,
                s.Size.Value, s.Quantity, s.Product.Price));
    }
}
