using System.ComponentModel.DataAnnotations;

namespace Shared;

public class Product : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Название от 1 до 200 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описание не более 1000 символов")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Цена не может быть отрицательной")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int Quantity { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price < 0)
        {
            yield return new ValidationResult("Цена не может быть отрицательной", [nameof(Price)]);
        }

        if (Quantity < 0)
        {
            yield return new ValidationResult("Количество не может быть отрицательным", [nameof(Quantity)]);
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Название не может быть пустым", [nameof(Name)]);
        }
    }
}
