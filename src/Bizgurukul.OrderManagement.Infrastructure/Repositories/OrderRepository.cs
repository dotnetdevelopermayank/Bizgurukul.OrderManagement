
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bizgurukul.OrderManagement.Infrastructure.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Order?> GetByIdWithItemsAsync(Guid orderId)
    {
        return await _dbSet
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(
     Guid userId,
     int page,
     int pageSize)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
    public async Task<int> GetCountByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .CountAsync(o => o.UserId == userId);
    }
}
