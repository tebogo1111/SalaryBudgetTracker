using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalaryBudgetTracker.Application.DTOs.SalaryEntries;
using SalaryBudgetTracker.Application.Interfaces;
using System.Security.Claims;

namespace SalaryBudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalaryEntriesController : ControllerBase
{
    private readonly ISalaryService _service;
    public SalaryEntriesController(ISalaryService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSalaryEntryDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        await _service.CreateSalaryEntryAsync(userId, dto);
        return Ok();
    }

    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<SalaryEntryDto?>> Get(int year, int month)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        var result = await _service.GetSalaryEntryAsync(userId, year, month);
        if (result == null) return NotFound();
        return Ok(result);
    }
}
