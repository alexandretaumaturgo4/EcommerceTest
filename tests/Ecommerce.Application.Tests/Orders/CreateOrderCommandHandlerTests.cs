using Ecommerce.Domain.Repositories;
using Ecommerce.Application.Features.Orders.Commands.CreateOrder;
using Ecommerce.Domain.Entities;
using Moq;

namespace Ecommerce.Application.Tests.Orders;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderWriteRepository> _repository = new();

    [Fact]
    public async Task Handle_ShouldCreateOrder_AsPendingWithComputedTotal()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), new[]
        {
            new CreateOrderItem("Keyboard", 2, 100m),
            new CreateOrderItem("Mouse", 1, 50m),
        });
        var handler = new CreateOrderCommandHandler(_repository.Object);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("Pending", result.Status);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(250m, result.TotalAmount);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task Handle_ShouldPersist_CallingAddAndSaveChanges()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), new[]
        {
            new CreateOrderItem("Headset", 1, 200m),
        });
        var handler = new CreateOrderCommandHandler(_repository.Object);

        await handler.Handle(command, CancellationToken.None);

        _repository.Verify(repository => repository.AddAsync(It.IsAny<OrderEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
