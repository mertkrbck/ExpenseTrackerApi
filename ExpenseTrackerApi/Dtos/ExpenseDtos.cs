using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerApi.Dtos;

public class ExpenseRequest : IValidatableObject
{
    [Required(ErrorMessage = "Tutar zorunlu.")]
    public decimal? Amount { get; set; }

    [Required(ErrorMessage = "Açıklama zorunlu.")]
    [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Tarih zorunlu.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Kategori zorunlu.")]
    public int? CategoryId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Amount is null)
            yield break;

        if (Amount <= 0)
            yield return new ValidationResult("Tutar 0'dan büyük olmalı.", [nameof(Amount)]);
        else if (Amount > 1_000_000_000)
            yield return new ValidationResult("Tutar çok büyük.", [nameof(Amount)]);
        else if (decimal.Round(Amount.Value, 2) != Amount.Value)
            yield return new ValidationResult("Tutar en fazla iki ondalık basamak içerebilir.", [nameof(Amount)]);
    }
}

public class ExpenseResponse
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = "";
    public DateOnly Date { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
}
