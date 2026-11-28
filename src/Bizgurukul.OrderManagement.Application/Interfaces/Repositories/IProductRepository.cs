using Bizgurukul.OrderManagement.Domain.Entities;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IReadOnlyList<Product>> GetByIdsAsync(
        IEnumerable<Guid> productIds);
}