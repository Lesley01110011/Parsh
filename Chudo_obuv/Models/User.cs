using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class User
{
    [BindNever]
    public long Id { get; set; }
    [BindNever]
    public long RoleId { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    public string LastName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Обязательное поле")]
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    [Required(ErrorMessage = "Обязательное поле")]
    [StringLength(50, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;
    [BindNever, ValidateNever]
    public Role Role { get; set; } = null!;
    [BindNever, ValidateNever]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
