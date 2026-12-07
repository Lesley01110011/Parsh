using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class StockItem
{
    [BindNever]
    public long Id { get; set; }
    [BindNever]
    public long ProductId { get; set; }
    [BindNever]
    public long SizeId { get; set; }
    [Range(typeof(long), "0", "9223372036854775807")]
    public long Quantity { get; set; }
    [BindNever, ValidateNever]
    public Size Size { get; set; } = null!;
    [BindNever, ValidateNever]
    public Product Product { get; set; } = null!;
    [BindNever, ValidateNever]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
