using ExpenseTrackerApi.Dtos;
using ExpenseTrackerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerApi.Controllers;

[ApiController]
[Route("api/expenses")]
public class ExpensesController(ExpenseService expenses, CategoryService categories) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponse>>> GetAll(int? categoryId, DateOnly? from, DateOnly? to)
    {
        if (from > to)
            return Problem(statusCode: 400, detail: "Başlangıç tarihi bitiş tarihinden sonra olamaz.");

        return await expenses.GetAllAsync(categoryId, from, to);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseResponse>> GetById(int id)
    {
        var expense = await expenses.GetByIdAsync(id);
        return expense is null ? ExpenseNotFound(id) : expense;
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Create(ExpenseRequest request)
    {
        if (!await categories.ExistsAsync(request.CategoryId!.Value))
            return CategoryNotFound();

        var created = await expenses.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExpenseResponse>> Update(int id, ExpenseRequest request)
    {
        if (!await categories.ExistsAsync(request.CategoryId!.Value))
            return CategoryNotFound();

        var updated = await expenses.UpdateAsync(id, request);
        return updated is null ? ExpenseNotFound(id) : updated;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await expenses.DeleteAsync(id) ? NoContent() : ExpenseNotFound(id);
    }

    private ObjectResult ExpenseNotFound(int id) =>
        Problem(statusCode: 404, detail: $"{id} numaralı harcama bulunamadı.");

    private ObjectResult CategoryNotFound() =>
        Problem(statusCode: 400, detail: "Böyle bir kategori yok.");
}
