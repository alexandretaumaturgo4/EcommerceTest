using MediatR;

namespace Ecommerce.Application.Features.Orders.Commands.CancelOrder;

public record CancelOrderCommand(Guid Id) : IRequest<OrderDto>;
