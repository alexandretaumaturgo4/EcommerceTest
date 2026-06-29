using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderWriteRepository _orders;

    public CreateOrderCommandHandler(IOrderWriteRepository orders)
    {
        _orders = orders;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var items = request.Items
            .Select(item => (item.ProductName, item.Quantity, item.UnitPrice))
            .ToList();

        var order = OrderEntity.Create(request.CustomerId, items);

        await _orders.AddAsync(order, cancellationToken);
        await _orders.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
