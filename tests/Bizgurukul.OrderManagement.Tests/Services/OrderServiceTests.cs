
using Bizgurukul.OrderManagement.Application.DTOs.Orders;
using Bizgurukul.OrderManagement.Application.Exceptions;
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Application.Services.Orders;
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Domain.Enums;
using Moq;

namespace Bizgurukul.OrderManagement.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly OrderService _orderService;

    private readonly Guid _userId = Guid.NewGuid();

    public OrderServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _orderRepositoryMock = new Mock<IOrderRepository>();

        _unitOfWorkMock
            .Setup(x => x.Products)
            .Returns(_productRepositoryMock.Object);

        _unitOfWorkMock
            .Setup(x => x.Orders)
            .Returns(_orderRepositoryMock.Object);

        _unitOfWorkMock
            .Setup(x => x.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.RollbackTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _orderService = new OrderService(_unitOfWorkMock.Object);
    }

    private static Product CreateProduct(int stock = 10)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
            Price = 100,
            StockQuantity = stock
        };
    }

    private static CreateOrderDto CreateOrderRequest(
        Guid productId,
        int quantity)
    {
        return new CreateOrderDto
        {
            Items = new List<CreateOrderItemDto>
            {
                new()
                {
                    ProductId = productId,
                    Quantity = quantity
                }
            }
        };
    }

    [Fact]
    public async Task PlaceOrderAsync_ValidOrder_CreatesOrderAndReducesStock()
    {
        // Arrange
        var product = CreateProduct(10);

        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync((IReadOnlyList<Product>)new List<Product>
            {
                product
            });

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        var request = CreateOrderRequest(product.Id, 2);

        // Act
        var result = await _orderService.PlaceOrderAsync(_userId, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_userId, result.UserId);
        Assert.Equal("Pending", result.Status);
        Assert.Equal(200m, result.TotalAmount);
        Assert.Equal(8, product.StockQuantity);

        Assert.Single(result.Items);
        Assert.Equal(100m, result.Items[0].UnitPrice);
        Assert.Equal(2, result.Items[0].Quantity);

        _unitOfWorkMock.Verify(
            x => x.BeginTransactionAsync(), Times.Once);

        _unitOfWorkMock.Verify(
            x => x.CommitTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_EmptyItems_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateOrderDto
        {
            Items = new List<CreateOrderItemDto>()
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _orderService.PlaceOrderAsync(_userId, request));
    }

    [Fact]
    public async Task PlaceOrderAsync_InvalidQuantity_ThrowsArgumentException()
    {
        // Arrange
        var product = CreateProduct();

        var request = CreateOrderRequest(product.Id, 0);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _orderService.PlaceOrderAsync(_userId, request));
    }

    [Fact]
    public async Task PlaceOrderAsync_ProductNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync((IReadOnlyList<Product>)new List<Product>());

        var request = CreateOrderRequest(productId, 1);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _orderService.PlaceOrderAsync(_userId, request));

        _unitOfWorkMock.Verify(
            x => x.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_InsufficientStock_ThrowsConflictException()
    {
        // Arrange
        var product = CreateProduct(2);

        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync((IReadOnlyList<Product>)new List<Product>
            {
                product
            });

        var request = CreateOrderRequest(product.Id, 5);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _orderService.PlaceOrderAsync(_userId, request));

        Assert.Equal(2, product.StockQuantity);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()), Times.Never);

        _unitOfWorkMock.Verify(
            x => x.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_DuplicateProductIds_CombinesQuantities()
    {
        // Arrange
        var product = CreateProduct(10);

        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync((IReadOnlyList<Product>)new List<Product>
            {
                product
            });

        Order? savedOrder = null;

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>()))
            .Callback<Order>(order => savedOrder = order)
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto
        {
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductId = product.Id, Quantity = 2 },
                new() { ProductId = product.Id, Quantity = 3 }
            }
        };

        // Act
        var result = await _orderService.PlaceOrderAsync(_userId, request);

        // Assert
        Assert.Equal(5, product.StockQuantity);
        Assert.NotNull(savedOrder);
        Assert.Single(savedOrder.OrderItems);
        Assert.Equal(5, savedOrder.OrderItems.First().Quantity);
        Assert.Equal(500m, result.TotalAmount);
    }

    [Fact]
    public async Task GetByIdAsync_OrderBelongsToAnotherUser_ThrowsForbiddenException()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _orderService.GetByIdAsync(order.Id, _userId, false));
    }

    [Fact]
    public async Task GetByIdAsync_OrderNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var orderId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(orderId))
            .ReturnsAsync((Order?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _orderService.GetByIdAsync(orderId, _userId, false));
    }

    [Fact]
    public async Task GetByIdAsync_AdminCanAccessAnotherUsersOrder()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.GetByIdAsync(
            order.Id, _userId, true);

        // Assert
        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task CancelOrderAsync_PendingOrder_RestoresStock()
    {
        // Arrange
        var product = CreateProduct(8);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = _userId,
            Status = OrderStatus.Pending,
            OrderItems = new List<OrderItem>
            {
                new()
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 2,
                    UnitPrice = 100
                }
            }
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act
        await _orderService.CancelOrderAsync(order.Id, _userId, false);

        // Assert
        Assert.Equal(10, product.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);

        _unitOfWorkMock.Verify(
            x => x.CommitTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_DeliveredOrder_ThrowsConflictException()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = _userId,
            Status = OrderStatus.Delivered,
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _orderService.CancelOrderAsync(order.Id, _userId, false));

        _unitOfWorkMock.Verify(
            x => x.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_AnotherUsersOrder_ThrowsForbiddenException()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _orderService.CancelOrderAsync(order.Id, _userId, false));
    }

    [Fact]
    public async Task MoveToNextStatusAsync_PendingOrder_MovesToConfirmed()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.MoveToNextStatusAsync(order.Id);

        // Assert
        Assert.Equal(OrderStatus.Confirmed.ToString(), result.Status);

        _orderRepositoryMock.Verify(
            x => x.Update(order), Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task MoveToNextStatusAsync_DeliveredOrder_ThrowsConflictException()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Status = OrderStatus.Delivered,
            OrderItems = new List<OrderItem>()
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdWithItemsAsync(order.Id))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _orderService.MoveToNextStatusAsync(order.Id));
    }
}
