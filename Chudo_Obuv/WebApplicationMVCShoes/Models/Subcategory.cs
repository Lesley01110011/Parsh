using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class Subcategory
{
    [BindNever]
    public long Id { get; set; }
    [BindNever]
    public long CategoryId { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    public string Name { get; set; } = string.Empty;
    [BindNever, ValidateNever]
    public Category Category { get; set; } = null!;
    [BindNever, ValidateNever]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
