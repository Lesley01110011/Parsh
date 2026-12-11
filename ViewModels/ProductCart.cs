namespace WebApplicationMVCShoes.ViewModels;

// Карточка модели объединяет данные товара и суммарный остаток всех размеров.
public record ProductCart(long Id, string Category, string Subcategory, string Name,
    string Image, string Production, string? Description, string? Composition,
    decimal BasePrice, decimal FinalPrice, long TotalQuantity)
{
    public bool HasDiscount => FinalPrice < BasePrice;
    public string QuantityStatus => TotalQuantity > 5 ? "много" : "мало";
}

public record ProductSize(long StockItemId, double Size, long Available);
public record ProductDetails(ProductCart Card, List<ProductSize> Sizes, bool HasDraft);
