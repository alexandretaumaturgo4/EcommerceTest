using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Repositories;

public interface IOrderWriteRepository : IUnitOfWork
{
    Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(OrderEntity order, CancellationToken cancellationToken = default);

    void Update(OrderEntity order);
}
