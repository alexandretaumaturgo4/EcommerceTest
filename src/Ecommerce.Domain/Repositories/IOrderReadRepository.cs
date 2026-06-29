using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Repositories;

public interface IOrderReadRepository
{
    Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderEntity>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
