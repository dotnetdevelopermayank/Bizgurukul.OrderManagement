using Bizgurukul.OrderManagement.Domain.Enums;

namespace Bizgurukul.OrderManagement.Domain.Entities;

public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}