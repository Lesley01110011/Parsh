using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class Manufacturer
{
    [BindNever]
    public long Id { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    public string Name { get; set; } = string.Empty;
    [BindNever, ValidateNever]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
