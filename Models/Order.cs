using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class Order
{
    [BindNever]
    public long Id { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    [RegularExpression(@"\d{4}-\d{2}-\d{2}")]
    public string OrderDate { get; set; } = string.Empty;
    [BindNever]
    public long UserId { get; set; }
    [BindNever, ValidateNever]
    public User User { get; set; } = null!;
    [BindNever, ValidateNever]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
