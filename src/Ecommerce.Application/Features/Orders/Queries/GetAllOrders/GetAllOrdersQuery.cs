using Ecommerce.Application.Common.Models;
using MediatR;

namespace Ecommerce.Application.Features.Orders.Queries.GetAllOrders;

public record GetAllOrdersQuery(int Page = 1, int PageSize = 10) : IRequest<PagedResult<OrderDto>>;
