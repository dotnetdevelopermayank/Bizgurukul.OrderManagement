using Bizgurukul.OrderManagement.Application.DTOs.Common;
using Bizgurukul.OrderManagement.Application.DTOs.Orders;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponseDto> PlaceOrderAsync(
        Guid userId,
        CreateOrderDto request);

    Task<OrderResponseDto> GetByIdAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin);

    Task<PagedResponseDto<OrderResponseDto>> GetMyOrdersAsync(
        Guid userId,
        int page,
        int pageSize);

    Task CancelOrderAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin);

    Task<OrderResponseDto> MoveToNextStatusAsync(Guid orderId);
}