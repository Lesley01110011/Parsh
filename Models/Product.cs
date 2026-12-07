using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class Product
{
    [BindNever]
    public long Id { get; set; }
    [BindNever]
    public long SubcategoryId { get; set; }
    [BindNever]
    public long ManufacturerId { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Обязательное поле")]
    public string Image { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Composition { get; set; }
    [Range(typeof(long), "0", "9223372036854775807")]
    public long Price { get; set; }
    [BindNever, ValidateNever]
    public Manufacturer Manufacturer { get; set; } = null!;
    [BindNever, ValidateNever]
    public Subcategory Subcategory { get; set; } = null!;
    [BindNever, ValidateNever]
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
