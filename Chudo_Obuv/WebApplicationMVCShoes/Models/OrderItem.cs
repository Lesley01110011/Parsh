using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class OrderItem
{
    [BindNever]
    public long OrderId { get; set; }
    [BindNever]
    public long StockItemId { get; set; }
    [Range(typeof(long), "1", "9223372036854775807")]
    public long Quantity { get; set; }
    [Range(typeof(decimal), "0", "92233720368547758")]
    public decimal UnitPrice { get; set; }
    [BindNever, ValidateNever]
    public StockItem StockItem { get; set; } = null!;
    [BindNever, ValidateNever]
    public Order Order { get; set; } = null!;
}
