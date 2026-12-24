using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Dtos;
using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Services;

public class CategoryService(AppDbContext db)
{
    public Task<List<CategoryResponse>> GetAllAsync()
    {
        return db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse { Id = c.Id, Name = c.Name })
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(int id)
    {
        return db.Categories.AnyAsync(c => c.Id == id);
    }

    public async Task<CategoryResponse?> CreateAsync(string name)
    {
        name = name.Trim();

        if (await db.Categories.AnyAsync(c => c.Name == name))
            return null;

        var category = new Category { Name = name };
        db.Categories.Add(category);

        await db.SaveChangesAsync();

        return new CategoryResponse { Id = category.Id, Name = category.Name };
    }
}
