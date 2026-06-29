using Ecommerce.Domain.Exceptions;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderReadRepository _orders;

    public GetOrderByIdQueryHandler(IOrderReadRepository orders)
    {
        _orders = orders;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Order", request.Id);

        return order.ToDto();
    }
}
