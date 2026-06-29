using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Features.Orders;

public static class OrderMappingExtensions
{
    public static OrderDto ToDto(this OrderEntity order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.CreatedAt,
        order.UpdatedAt,
        order.TotalAmount,
        order.Items.Select(item => item.ToDto()).ToList());

    public static OrderItemDto ToDto(this OrderItemEntity item) => new(
        item.Id,
        item.OrderId,
        item.ProductName,
        item.Quantity,
        item.UnitPrice,
        item.Total);
}
