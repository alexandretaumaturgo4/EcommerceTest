using Ecommerce.Domain.Exceptions;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Features.Orders.Commands.CancelOrder;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, OrderDto>
{
    private readonly IOrderWriteRepository _orders;

    public CancelOrderCommandHandler(IOrderWriteRepository orders)
    {
        _orders = orders;
    }

    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Order", request.Id);

        order.Cancel();

        _orders.Update(order);
        await _orders.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
