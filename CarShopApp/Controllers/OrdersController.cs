using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarShopApp.Exceptions;
using CarShopApp.Models;
using CarShopApp.Services;

namespace CarShopApp.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
        => Ok(await _orderService.GetAllAsync());

    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponseDto>), 200)]
    public async Task<IActionResult> GetMy()
        => Ok(await _orderService.GetMyOrdersAsync(CurrentUserId()));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _orderService.GetByIdAsync(id, CurrentUserId(), IsAdmin()));

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponseDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        var result = await _orderService.CreateAsync(dto, CurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(OrderResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        => Ok(await _orderService.UpdateStatusAsync(id, dto.Status, CurrentUserId(), IsAdmin()));

    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(OrderResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Cancel(int id)
        => Ok(await _orderService.CancelAsync(id, CurrentUserId(), IsAdmin()));

    private string CurrentUserId()
        => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAppException("Cannot resolve user.");

    private bool IsAdmin()
        => User.IsInRole("Admin") || User.IsInRole("Manager");
}
