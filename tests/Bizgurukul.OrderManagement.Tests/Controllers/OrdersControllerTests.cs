
using System.Security.Claims;
using Bizgurukul.OrderManagement.API.Controllers;
using Bizgurukul.OrderManagement.Application.DTOs.Common;
using Bizgurukul.OrderManagement.Application.DTOs.Orders;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bizgurukul.OrderManagement.Tests.Controllers;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly OrdersController _controller;
    private readonly Guid _userId = Guid.NewGuid();

    public OrdersControllerTests()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _controller = new OrdersController(_orderServiceMock.Object);

        SetUser(_userId, "Customer");
    }

    private void SetUser(Guid userId, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };
    }

    [Fact]
    public async Task PlaceOrder_ValidRequest_Returns201Created()
    {
        // Arrange
        var request = new CreateOrderDto
        {
            Items = new List<CreateOrderItemDto>()
        };

        var response = new OrderResponseDto
        {
            Id = Guid.NewGuid(),
            UserId = _userId,
            Status = "Pending"
        };

        _orderServiceMock
            .Setup(x => x.PlaceOrderAsync(_userId, request))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.PlaceOrder(request);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
        Assert.Equal(response, objectResult.Value);

        _orderServiceMock.Verify(
            x => x.PlaceOrderAsync(_userId, request),
            Times.Once);
    }

    [Fact]
    public async Task GetById_CustomerRequestsOrder_Returns200OK()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        var response = new OrderResponseDto
        {
            Id = orderId,
            UserId = _userId
        };

        _orderServiceMock
            .Setup(x => x.GetByIdAsync(orderId, _userId, false))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(response, okResult.Value);
    }

    [Fact]
    public async Task GetById_AdminRequestsOrder_PassesAdminFlag()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        SetUser(_userId, "Admin");

        var response = new OrderResponseDto
        {
            Id = orderId,
            UserId = Guid.NewGuid()
        };

        _orderServiceMock
            .Setup(x => x.GetByIdAsync(orderId, _userId, true))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _orderServiceMock.Verify(
            x => x.GetByIdAsync(orderId, _userId, true),
            Times.Once);
    }

    [Fact]
    public async Task GetMyOrders_ValidRequest_Returns200OK()
    {
        // Arrange
        var response = new PagedResponseDto<OrderResponseDto>
        {
            Items = new List<OrderResponseDto>(),
            Page = 1,
            PageSize = 10,
            TotalRecords = 0
        };

        _orderServiceMock
            .Setup(x => x.GetMyOrdersAsync(_userId, 1, 10))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(response, okResult.Value);
    }

    [Fact]
    public async Task GetMyOrders_CustomPagination_PassesCorrectValues()
    {
        // Arrange
        var response = new PagedResponseDto<OrderResponseDto>
        {
            Items = new List<OrderResponseDto>(),
            Page = 2,
            PageSize = 5,
            TotalRecords = 0
        };

        _orderServiceMock
            .Setup(x => x.GetMyOrdersAsync(_userId, 2, 5))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.GetMyOrders(2, 5);

        // Assert
        Assert.IsType<OkObjectResult>(result);

        _orderServiceMock.Verify(
            x => x.GetMyOrdersAsync(_userId, 2, 5),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrder_ValidRequest_Returns204NoContent()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        _orderServiceMock
            .Setup(x => x.CancelOrderAsync(orderId, _userId, false))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelOrder(orderId);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _orderServiceMock.Verify(
            x => x.CancelOrderAsync(orderId, _userId, false),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrder_AdminRequest_PassesAdminFlag()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        SetUser(_userId, "Admin");

        _orderServiceMock
            .Setup(x => x.CancelOrderAsync(orderId, _userId, true))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelOrder(orderId);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _orderServiceMock.Verify(
            x => x.CancelOrderAsync(orderId, _userId, true),
            Times.Once);
    }

    [Fact]
    public async Task MoveToNextStatus_ValidRequest_Returns200OK()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        var response = new OrderResponseDto
        {
            Id = orderId,
            Status = "Confirmed"
        };

        _orderServiceMock
            .Setup(x => x.MoveToNextStatusAsync(orderId))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.MoveToNextStatus(orderId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(response, okResult.Value);
    }

    [Fact]
    public async Task PlaceOrder_InvalidUserIdentity_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new[]
                        {
                            new Claim(
                                ClaimTypes.NameIdentifier,
                                "invalid-guid")
                        },
                        "TestAuth"))
            }
        };

        var request = new CreateOrderDto
        {
            Items = new List<CreateOrderItemDto>()
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _controller.PlaceOrder(request));
    }
}
