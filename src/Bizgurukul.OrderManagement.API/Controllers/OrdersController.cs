
using System.Security.Claims;
using Bizgurukul.OrderManagement.Application.DTOs.Orders;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bizgurukul.OrderManagement.API.Controllers;

[ApiController]
[Route("orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> PlaceOrder(
        [FromBody] CreateOrderDto request)
    {
        var userId = GetCurrentUserId();

        var response = await _orderService.PlaceOrderAsync(
            userId, request);

        return StatusCode(
            StatusCodes.Status201Created, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var response = await _orderService.GetByIdAsync(
            id, userId, isAdmin);

        return Ok(response);
    }

    [HttpGet]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = GetCurrentUserId();

        var response = await _orderService.GetMyOrdersAsync(
            userId, page, pageSize);

        return Ok(response);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        await _orderService.CancelOrderAsync(
            id, userId, isAdmin);

        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MoveToNextStatus(Guid id)
    {
        var response = await _orderService.MoveToNextStatusAsync(id);

        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }
}
