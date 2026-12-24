namespace ExpenseTrackerApi.Dtos;

public class MonthlyReportResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Total { get; set; }
    public int ExpenseCount { get; set; }
    public List<CategoryTotal> Categories { get; set; } = [];
}

public class CategoryTotal
{
    public string CategoryName { get; set; } = "";
    public decimal Total { get; set; }
    public int ExpenseCount { get; set; }
}
