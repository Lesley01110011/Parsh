using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebApplicationMVCShoes.ViewModels;

public sealed class StockRangeInput : IValidatableObject
{
    [BindRequired, Required(ErrorMessage = "Укажите название проверки."), StringLength(50, MinimumLength = 3, ErrorMessage = "Введите от 3 до 50 символов.")]
    public string Label { get; set; } = "Остатки";

    [BindRequired, Range(0, int.MaxValue, ErrorMessage = "Минимум должен быть неотрицательным целым числом.")]
    public int Minimum { get; set; }

    [BindRequired, Range(0, int.MaxValue, ErrorMessage = "Максимум должен быть неотрицательным целым числом.")]
    public int Maximum { get; set; } = 100;

    [BindNever]
    public string? ServerNote { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Оба числа могут быть допустимы по отдельности, но образовывать неверный диапазон.
        if (Maximum < Minimum)
            yield return new ValidationResult("Максимум не может быть меньше минимума.", new[] { nameof(Maximum) });
    }
}

public record DiagnosticsPage(StockRangeInput Input, List<CatalogRow> Rows, bool Submitted, bool Valid, bool Connected);
