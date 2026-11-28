using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Bizgurukul.OrderManagement.Application.Services.Auth;
using Bizgurukul.OrderManagement.Application.Services.Orders;
using Bizgurukul.OrderManagement.Application.Services.Products;
using Bizgurukul.OrderManagement.Application.Settings;
using Bizgurukul.OrderManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bizgurukul.OrderManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register application services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();

        // Register password hasher
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        // Register JWT settings
        services.Configure<JwtSettings>(
            configuration.GetSection("JwtSettings"));

        return services;
    }
}