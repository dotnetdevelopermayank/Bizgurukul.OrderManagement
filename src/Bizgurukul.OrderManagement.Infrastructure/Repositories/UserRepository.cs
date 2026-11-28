
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bizgurukul.OrderManagement.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}
