namespace Ecommerce.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderItem(
    string ProductName,
    int Quantity,
    decimal UnitPrice);
