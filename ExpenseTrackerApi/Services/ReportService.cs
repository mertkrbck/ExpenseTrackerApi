using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Services;

public class ReportService(AppDbContext db)
{
    public async Task<MonthlyReportResponse> GetMonthlyAsync(int year, int month)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1);

        var categories = await db.Expenses
            .Where(e => e.Date >= start && e.Date < end)
            .GroupBy(e => e.Category.Name)
            .Select(g => new CategoryTotal
            {
                CategoryName = g.Key,
                Total = g.Sum(e => e.Amount),
                ExpenseCount = g.Count()
            })
            .OrderByDescending(c => c.Total)
            .ToListAsync();

        return new MonthlyReportResponse
        {
            Year = year,
            Month = month,
            Total = categories.Sum(c => c.Total),
            ExpenseCount = categories.Sum(c => c.ExpenseCount),
            Categories = categories
        };
    }
}
