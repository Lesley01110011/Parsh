using System.ComponentModel.DataAnnotations;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.ViewModels;

public record CatalogPage(List<ProductCart> Cards, List<Category> Categories,
    List<Subcategory> Subcategories, string? Search, long? Category, long? Subcategory, string? Sort);

public class RegistrationForm
{
    [Required(ErrorMessage = "Введите логин."), StringLength(50, MinimumLength = 3, ErrorMessage = "Введите от 3 до 50 символов.")]
    public string Login { get; set; } = "";
    [Required(ErrorMessage = "Введите фамилию."), StringLength(100, ErrorMessage = "Введите не более 100 символов.")]
    [RegularExpression(@"^[\p{L}\p{M}]+(?:[ '\u2019-][\p{L}\p{M}]+)*$", ErrorMessage = "В ФИО используйте буквы, между частями имени допустимы пробел, апостроф и дефис.")]
    public string LastName { get; set; } = "";
    [Required(ErrorMessage = "Введите имя."), StringLength(100, ErrorMessage = "Введите не более 100 символов.")]
    [RegularExpression(@"^[\p{L}\p{M}]+(?:[ '\u2019-][\p{L}\p{M}]+)*$", ErrorMessage = "В ФИО используйте буквы, между частями имени допустимы пробел, апостроф и дефис.")]
    public string FirstName { get; set; } = "";
    [StringLength(100, ErrorMessage = "Введите не более 100 символов.")]
    [RegularExpression(@"^[\p{L}\p{M}]+(?:[ '\u2019-][\p{L}\p{M}]+)*$", ErrorMessage = "В ФИО используйте буквы, между частями имени допустимы пробел, апостроф и дефис.")]
    public string? MiddleName { get; set; }
}

public static class ShopRoles
{
    public const string Admin = "Администратор";
    public const string Manager = "Менеджер";
    public const string Customer = "Авторизованный пользователь";
    public const string Staff = Admin + "," + Manager;
}

public record Choice(long Id, string Name, long Available, decimal Price);
public class OrderLineInput
{
    public long StockItemId { get; set; }
    public long Quantity { get; set; }
}

public class OrderForm
{
    public List<OrderLineInput> Lines { get; set; } = new();
    public long CustomerId { get; set; }
    public string? OrderDate { get; set; }
    public string? Token { get; set; } = "";
    public string? Version { get; set; } = "";
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public List<Choice> Choices { get; set; } = new();
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public List<User> Customers { get; set; } = new();
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public long? OrderId { get; set; }
}
