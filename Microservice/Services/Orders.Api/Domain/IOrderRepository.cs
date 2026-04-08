using System.Linq.Expressions;

namespace Orders.Api.Domain;

public interface IOrderRepository
{
    ValueTask<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> FindAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(Order entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order entity, CancellationToken cancellationToken = default);
}
