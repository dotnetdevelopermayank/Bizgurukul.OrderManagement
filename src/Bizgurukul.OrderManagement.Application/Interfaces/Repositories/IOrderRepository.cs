using Bizgurukul.OrderManagement.Domain.Entities;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Repositories;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetByIdWithItemsAsync(Guid orderId);

    Task<IReadOnlyList<Order>> GetByUserIdAsync(
        Guid userId,
        int page,
        int pageSize);

    Task<int> GetCountByUserIdAsync(Guid userId);
}