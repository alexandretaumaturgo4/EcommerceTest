using Ecommerce.Domain.Exceptions;
using Ecommerce.Domain.Repositories;
using Ecommerce.Application.Features.Orders.Queries.GetOrderById;
using Ecommerce.Domain.Entities;
using Moq;

namespace Ecommerce.Application.Tests.Orders;

public class GetOrderByIdQueryHandlerTests
{
    private readonly Mock<IOrderReadRepository> _repository = new();

    [Fact]
    public async Task Handle_WhenOrderExists_ShouldReturnDto()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), new[] { ("Monitor", 1, 1200m) });

        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var handler = new GetOrderByIdQueryHandler(_repository.Object);

        var result = await handler.Handle(new GetOrderByIdQuery(order.Id), CancellationToken.None);

        Assert.Equal(order.Id, result.Id);
        var item = Assert.Single(result.Items);
        Assert.Equal("Monitor", item.ProductName);
    }

    [Fact]
    public async Task Handle_WhenOrderDoesNotExist_ShouldThrowNotFound()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderEntity?)null);

        var handler = new GetOrderByIdQueryHandler(_repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetOrderByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
