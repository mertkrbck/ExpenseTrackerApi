using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerApi.Dtos;

public class CategoryRequest
{
    [Required(ErrorMessage = "Kategori adı boş olamaz.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    public string? Name { get; set; }
}

public class CategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
