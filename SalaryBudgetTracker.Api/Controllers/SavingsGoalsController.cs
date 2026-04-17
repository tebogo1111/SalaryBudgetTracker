using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalaryBudgetTracker.Application.DTOs.SavingsGoals;
using SalaryBudgetTracker.Application.Interfaces;
using System.Security.Claims;

namespace SalaryBudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SavingsGoalsController : ControllerBase
{
    private readonly ISavingsGoalService _service;
    public SavingsGoalsController(ISavingsGoalService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSavingsGoalDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        await _service.CreateSavingsGoalAsync(userId, dto);
        return Ok();
    }

    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<SavingsGoalDto?>> Get(int year, int month)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        var result = await _service.GetSavingsGoalAsync(userId, year, month);
        if (result == null) return NotFound();
        return Ok(result);
    }
}
