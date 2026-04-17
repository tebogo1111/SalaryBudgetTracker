using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalaryBudgetTracker.Application.DTOs.Expenses;
using SalaryBudgetTracker.Application.Interfaces;
using System.Security.Claims;

namespace SalaryBudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _service;
    public ExpensesController(IExpenseService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        await _service.CreateExpenseAsync(userId, dto);
        return Ok();
    }

    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<List<ExpenseDto>>> Get(int year, int month)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        var result = await _service.GetExpensesAsync(userId, year, month);
        return Ok(result);
    }
}
