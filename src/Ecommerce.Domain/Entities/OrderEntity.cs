using Ecommerce.Domain.Common;
using Ecommerce.Domain.Enums;
using Ecommerce.Domain.Exceptions;

namespace Ecommerce.Domain.Entities;

public class OrderEntity : BaseEntity
{
    private readonly List<OrderItemEntity> _items = new();

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItemEntity> Items => _items.AsReadOnly();

    public decimal TotalAmount => _items.Sum(item => item.Total);

    private OrderEntity()
    {
    }

    private OrderEntity(Guid customerId)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("CustomerId is required.");

        CustomerId = customerId;
        Status = OrderStatus.Pending;
    }

    public static OrderEntity Create(
        Guid customerId,
        IReadOnlyCollection<(string ProductName, int Quantity, decimal UnitPrice)> items)
    {
        if (items is null || items.Count == 0)
            throw new DomainException("An order must have at least one item.");

        var order = new OrderEntity(customerId);

        foreach (var (productName, quantity, unitPrice) in items)
            order._items.Add(new OrderItemEntity(order.Id, productName, quantity, unitPrice));

        return order;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only pending orders can be confirmed.");

        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only pending orders can be cancelled.");

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}
