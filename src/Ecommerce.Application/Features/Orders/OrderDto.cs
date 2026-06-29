namespace Ecommerce.Application.Features.Orders;

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items);
