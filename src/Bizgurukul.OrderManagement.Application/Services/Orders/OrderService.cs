using Bizgurukul.OrderManagement.Application.DTOs.Common;
using Bizgurukul.OrderManagement.Application.DTOs.Orders;
using Bizgurukul.OrderManagement.Application.Exceptions;
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Domain.Enums;

namespace Bizgurukul.OrderManagement.Application.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // 1. Place a new order
    public async Task<OrderResponseDto> PlaceOrderAsync(
        Guid userId,
        CreateOrderDto request)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            throw new ArgumentException(
                "An order must contain at least one item.");
        }

        if (request.Items.Any(item =>
            item.ProductId == Guid.Empty || item.Quantity <= 0))
        {
            throw new ArgumentException(
                "Every order item must have a valid product ID and quantity.");
        }

        // Combine duplicate product IDs to prevent stock-check bypass.
        var requestedItems = request.Items
            .GroupBy(item => item.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                Quantity = group.Sum(item => item.Quantity)
            })
            .ToList();

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var productIds = requestedItems
                .Select(item => item.ProductId)
                .ToList();

            var products = await _unitOfWork.Products
                .GetByIdsAsync(productIds);

            if (products.Count != requestedItems.Count)
            {
                throw new NotFoundException(
                    "One or more products were not found.");
            }

            // Check ALL stock before changing any stock.
            foreach (var item in requestedItems)
            {
                var product = products.First(
                    p => p.Id == item.ProductId);

                if (product.StockQuantity < item.Quantity)
                {
                    throw new ConflictException(
                        $"Insufficient stock for product '{product.Name}'.");
                }
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in requestedItems)
            {
                var product = products.First(
                    p => p.Id == item.ProductId);

                // Reduce stock only after all products pass validation.
                product.StockQuantity -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Product = product,
                    Quantity = item.Quantity,

                    // Save the price at purchase time.
                    UnitPrice = product.Price
                });

                order.TotalAmount += product.Price * item.Quantity;
            }

            await _unitOfWork.Orders.AddAsync(order);

            await _unitOfWork.CommitTransactionAsync();

            return MapToResponse(order);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    // 2. Get an order by ID
    public async Task<OrderResponseDto> GetByIdAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin)
    {
        var order = await _unitOfWork.Orders
            .GetByIdWithItemsAsync(orderId);

        if (order is null)
        {
            throw new NotFoundException(
                $"Order with ID '{orderId}' was not found.");
        }

        if (!isAdmin && order.UserId != currentUserId)
        {
            throw new ForbiddenException(
                "You are not allowed to access this order.");
        }

        return MapToResponse(order);
    }

    // 3. Get customer's orders with pagination
    public async Task<PagedResponseDto<OrderResponseDto>> GetMyOrdersAsync(
        Guid userId,
        int page,
        int pageSize)
    {
        if (page < 1)
        {
            throw new ArgumentException(
                "Page must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException(
                "Page size must be between 1 and 100.");
        }

        var orders = await _unitOfWork.Orders
            .GetByUserIdAsync(userId, page, pageSize);

        var totalRecords = await _unitOfWork.Orders
            .GetCountByUserIdAsync(userId);

        return new PagedResponseDto<OrderResponseDto>
        {
            Items = orders.Select(MapToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords
        };
    }

    // 4. Cancel an order and restore stock
    public async Task CancelOrderAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var order = await _unitOfWork.Orders
                .GetByIdWithItemsAsync(orderId);

            if (order is null)
            {
                throw new NotFoundException(
                    $"Order with ID '{orderId}' was not found.");
            }

            if (!isAdmin && order.UserId != currentUserId)
            {
                throw new ForbiddenException(
                    "You are not allowed to cancel this order.");
            }

            if (order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Confirmed)
            {
                throw new ConflictException(
                    "Only Pending or Confirmed orders can be cancelled.");
            }

            foreach (var item in order.OrderItems)
            {
                item.Product.StockQuantity += item.Quantity;
            }

            order.Status = OrderStatus.Cancelled;

            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    // 5. Move order to the next status
    public async Task<OrderResponseDto> MoveToNextStatusAsync(
        Guid orderId)
    {
        var order = await _unitOfWork.Orders
            .GetByIdWithItemsAsync(orderId);

        if (order is null)
        {
            throw new NotFoundException(
                $"Order with ID '{orderId}' was not found.");
        }

        order.Status = order.Status switch
        {
            OrderStatus.Pending => OrderStatus.Confirmed,
            OrderStatus.Confirmed => OrderStatus.Shipped,
            OrderStatus.Shipped => OrderStatus.Delivered,

            _ => throw new ConflictException(
                $"Order cannot move to the next status from '{order.Status}'.")
        };

        _unitOfWork.Orders.Update(order);

        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(order);
    }

    // Convert entity to response DTO
    private static OrderResponseDto MapToResponse(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            UserId = order.UserId,
            CreatedAt = order.CreatedAt,
            Status = order.Status.ToString(),
            TotalAmount = order.TotalAmount,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.UnitPrice * item.Quantity
                }).ToList()
        };
    }
}