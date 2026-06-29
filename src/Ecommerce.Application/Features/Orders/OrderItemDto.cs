namespace Ecommerce.Application.Features.Orders;

public record OrderItemDto(
    Guid Id,
    Guid OrderId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Total);
