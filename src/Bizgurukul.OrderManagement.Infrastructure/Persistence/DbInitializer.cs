
using Bizgurukul.OrderManagement.Domain.Entities;
using Bizgurukul.OrderManagement.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Bizgurukul.OrderManagement.Infrastructure.Persistence;

public class DbInitializer
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public DbInitializer(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task InitializeAsync(
        IConfiguration configuration)
    {
        await _context.Database.MigrateAsync();

        var adminEmail = configuration["SeedUsers:AdminEmail"];
        var adminPassword = configuration["SeedUsers:AdminPassword"];

        var customerEmail = configuration["SeedUsers:CustomerEmail"];
        var customerPassword = configuration["SeedUsers:CustomerPassword"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword) ||
            string.IsNullOrWhiteSpace(customerEmail) ||
            string.IsNullOrWhiteSpace(customerPassword))
        {
            throw new InvalidOperationException(
                "Seed user configuration is missing.");
        }

        await CreateUserIfNotExistsAsync(
            adminEmail, adminPassword, UserRole.Admin);

        await CreateUserIfNotExistsAsync(
            customerEmail, customerPassword, UserRole.Customer);

        await _context.SaveChangesAsync();
    }

    private async Task CreateUserIfNotExistsAsync(
        string email,
        string password,
        UserRole role)
    {
        email = email.Trim().ToLowerInvariant();

        var exists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (exists)
            return;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Role = role
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user, password);

        await _context.Users.AddAsync(user);
    }
}
