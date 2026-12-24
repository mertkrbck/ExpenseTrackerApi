using System.ComponentModel.DataAnnotations;
using ExpenseTrackerApi.Dtos;
using ExpenseTrackerApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ExpenseTrackerApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService reports) : ControllerBase
{
    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlyReportResponse>> GetMonthly(
        [BindRequired, Range(2000, 2100, ErrorMessage = "Yıl 2000 ile 2100 arasında olmalı.")] int year,
        [BindRequired, Range(1, 12, ErrorMessage = "Ay 1 ile 12 arasında olmalı.")] int month)
    {
        return await reports.GetMonthlyAsync(year, month);
    }
}
