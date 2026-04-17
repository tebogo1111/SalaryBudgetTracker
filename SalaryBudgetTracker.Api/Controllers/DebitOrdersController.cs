using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalaryBudgetTracker.Application.DTOs.DebitOrders;
using SalaryBudgetTracker.Application.Interfaces;
using System.Security.Claims;

namespace SalaryBudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DebitOrdersController : ControllerBase
{
    private readonly IDebitOrderService _service;
    public DebitOrdersController(IDebitOrderService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDebitOrderDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        await _service.CreateDebitOrderAsync(userId, dto);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<List<DebitOrderDto>>> Get()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        var result = await _service.GetDebitOrdersAsync(userId);
        return Ok(result);
    }
}
