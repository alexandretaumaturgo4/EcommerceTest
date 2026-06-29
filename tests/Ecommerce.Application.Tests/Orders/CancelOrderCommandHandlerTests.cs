using Ecommerce.Domain.Exceptions;
using Ecommerce.Domain.Repositories;
using Ecommerce.Application.Features.Orders.Commands.CancelOrder;
using Ecommerce.Domain.Entities;
using Moq;

namespace Ecommerce.Application.Tests.Orders;

public class CancelOrderCommandHandlerTests
{
    private readonly Mock<IOrderWriteRepository> _repository = new();

    [Fact]
    public async Task Handle_WhenOrderExists_ShouldCancelAndPersist()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), new[] { ("Desk", 1, 800m) });

        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var handler = new CancelOrderCommandHandler(_repository.Object);

        var result = await handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal("Cancelled", result.Status);
        _repository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenOrderDoesNotExist_ShouldThrowNotFound()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderEntity?)null);

        var handler = new CancelOrderCommandHandler(_repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new CancelOrderCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
