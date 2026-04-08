using Shared.Abstractions;

namespace Orders.Domain
{
    public interface IOrderRepository : IRepository<Order, Guid>
    {
        Task<IReadOnlyList<Order>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    }
}
