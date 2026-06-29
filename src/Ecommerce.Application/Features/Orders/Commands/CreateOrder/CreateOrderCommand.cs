using MediatR;

namespace Ecommerce.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid CustomerId,
    IReadOnlyList<CreateOrderItem> Items) : IRequest<OrderDto>;
