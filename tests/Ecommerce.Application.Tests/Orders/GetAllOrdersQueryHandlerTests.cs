using Ecommerce.Application.Features.Orders.Queries.GetAllOrders;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Repositories;
using Moq;

namespace Ecommerce.Application.Tests.Orders;

public class GetAllOrdersQueryHandlerTests
{
    private readonly Mock<IOrderReadRepository> _repository = new();

    [Fact]
    public async Task Handle_ShouldReturnPagedResult_WithRequestedPageAndTotalCount()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), new[] { ("Keyboard", 1, 100m) });

        _repository
            .Setup(repository => repository.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);
        _repository
            .Setup(repository => repository.GetPagedAsync(2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { order });

        var handler = new GetAllOrdersQueryHandler(_repository.Object);

        var result = await handler.Handle(new GetAllOrdersQuery(2, 10), CancellationToken.None);

        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Single(result.Items);
        _repository.Verify(repository => repository.GetPagedAsync(2, 10, It.IsAny<CancellationToken>()), Times.Once);
    }
}
