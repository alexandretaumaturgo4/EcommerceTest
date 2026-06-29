using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Ecommerce.Domain.Exceptions;

namespace Ecommerce.Application.Tests.Domain;

public class OrderEntityTests
{
    private static (string ProductName, int Quantity, decimal UnitPrice)[] OneItem()
        => new[] { ("Keyboard", 2, 100m) };

    [Fact]
    public void Create_ShouldStartPending_WithItems()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), OneItem());

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Create_WithoutItems_ShouldThrow()
    {
        Assert.Throws<DomainException>(
            () => OrderEntity.Create(Guid.NewGuid(), Array.Empty<(string, int, decimal)>()));
    }

    [Fact]
    public void Create_ShouldComputeTotalAmount_InDomain()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), new[]
        {
            ("Keyboard", 2, 100m),
            ("Mouse", 3, 50m),
        });

        // 2 * 100 + 3 * 50
        Assert.Equal(350m, order.TotalAmount);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-1, 100)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public void Create_WithNonPositiveQuantityOrPrice_ShouldThrow(int quantity, decimal unitPrice)
    {
        Assert.Throws<DomainException>(
            () => OrderEntity.Create(Guid.NewGuid(), new[] { ("Item", quantity, unitPrice) }));
    }

    [Fact]
    public void Cancel_PendingOrder_ShouldBecomeCancelled()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), OneItem());

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_NonPendingOrder_ShouldThrow()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), OneItem());
        order.Confirm();

        Assert.Throws<DomainException>(() => order.Cancel());
    }
}
