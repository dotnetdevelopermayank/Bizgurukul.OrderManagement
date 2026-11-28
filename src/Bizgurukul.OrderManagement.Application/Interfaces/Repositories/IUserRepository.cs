using Bizgurukul.OrderManagement.Domain.Entities;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}