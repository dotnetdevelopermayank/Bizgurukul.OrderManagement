namespace Bizgurukul.OrderManagement.Application.DTOs.Orders;

public class OrderResponseDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public List<OrderItemResponseDto> Items { get; set; } = new();
}