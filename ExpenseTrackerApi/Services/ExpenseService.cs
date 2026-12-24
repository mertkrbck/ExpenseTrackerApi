using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Dtos;
using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Services;

public class ExpenseService(AppDbContext db)
{
    public Task<List<ExpenseResponse>> GetAllAsync(int? categoryId, DateOnly? from, DateOnly? to)
    {
        IQueryable<Expense> query = db.Expenses;

        if (categoryId is not null)
            query = query.Where(e => e.CategoryId == categoryId);

        if (from is not null)
            query = query.Where(e => e.Date >= from);

        if (to is not null)
            query = query.Where(e => e.Date <= to);

        return ToResponse(query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id))
            .ToListAsync();
    }

    public Task<ExpenseResponse?> GetByIdAsync(int id)
    {
        return ToResponse(db.Expenses.Where(e => e.Id == id)).FirstOrDefaultAsync();
    }

    public async Task<ExpenseResponse> CreateAsync(ExpenseRequest request)
    {
        var expense = new Expense();
        CopyValues(request, expense);

        db.Expenses.Add(expense);
        await db.SaveChangesAsync();

        return (await GetByIdAsync(expense.Id))!;
    }

    public async Task<ExpenseResponse?> UpdateAsync(int id, ExpenseRequest request)
    {
        var expense = await db.Expenses.FindAsync(id);
        if (expense is null)
            return null;

        CopyValues(request, expense);
        await db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var expense = await db.Expenses.FindAsync(id);
        if (expense is null)
            return false;

        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
        return true;
    }

    private static void CopyValues(ExpenseRequest request, Expense expense)
    {
        expense.Amount = request.Amount!.Value;
        expense.Description = request.Description!.Trim();
        expense.Date = request.Date!.Value;
        expense.CategoryId = request.CategoryId!.Value;
    }

    private static IQueryable<ExpenseResponse> ToResponse(IQueryable<Expense> query)
    {
        return query.Select(e => new ExpenseResponse
        {
            Id = e.Id,
            Amount = e.Amount,
            Description = e.Description,
            Date = e.Date,
            CategoryId = e.CategoryId,
            CategoryName = e.Category.Name
        });
    }
}
