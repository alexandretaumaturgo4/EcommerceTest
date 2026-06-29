using Ecommerce.Application.Common.Models;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Features.Orders.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, PagedResult<OrderDto>>
{
    private readonly IOrderReadRepository _orders;

    public GetAllOrdersQueryHandler(IOrderReadRepository orders)
    {
        _orders = orders;
    }

    public async Task<PagedResult<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var totalCount = await _orders.CountAsync(cancellationToken);
        var orders = await _orders.GetPagedAsync(request.Page, request.PageSize, cancellationToken); 
        var items = orders.Select(order => order.ToDto()).ToList();

        return new PagedResult<OrderDto>(items, request.Page, request.PageSize, totalCount);
    }
}
