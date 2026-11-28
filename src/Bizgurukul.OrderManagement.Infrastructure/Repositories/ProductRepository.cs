
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bizgurukul.OrderManagement.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(
        IEnumerable<Guid> productIds)
    {
        var ids = productIds.Distinct().ToList();

        return await _dbSet
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();
    }
}
