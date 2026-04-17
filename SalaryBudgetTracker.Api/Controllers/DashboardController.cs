using Microsoft.AspNetCore.Mvc;
using SalaryBudgetTracker.Application.DTOs.Dashboard;
using SalaryBudgetTracker.Application.Interfaces;
using System.Security.Claims;

namespace SalaryBudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<DashboardSummaryDto>> Get(int year, int month)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        var summary = await _dashboardService.GetDashboardSummaryAsync(userId, year, month);
        return Ok(summary);
    }
}
