using ExpenseTrackerApi.Dtos;
using ExpenseTrackerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CategoryService categories) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll()
    {
        return await categories.GetAllAsync();
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var created = await categories.CreateAsync(request.Name!);

        if (created is null)
            return Problem(statusCode: 409, detail: "Bu isimde bir kategori zaten var.");

        return StatusCode(201, created);
    }
}
