using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace WebApplicationMVCShoes.Models;
public class Size
{
    [BindNever]
    public long Id { get; set; }
    [Range(double.Epsilon, double.MaxValue)]
    public double Value { get; set; }
    [BindNever, ValidateNever]
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
