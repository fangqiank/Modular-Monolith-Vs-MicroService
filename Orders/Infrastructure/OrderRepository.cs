using Microsoft.EntityFrameworkCore;
using Orders.Domain;
using System.Linq.Expressions;

namespace Orders.Infrastructure
{
    internal sealed class OrderRepository(OrdersDbContext context) : IOrderRepository
    {
        public async Task AddAsync(Order entity, CancellationToken cancellationToken = default)
        {
            await context.Orders.AddAsync(entity, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Order entity, CancellationToken cancellationToken = default)
        {
            context.Orders.Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> FindAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await context.Orders
                .Include(o => o.Lines)
                .Where(predicate)
                .ToListAsync(cancellationToken);
        }

        public async ValueTask<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.Orders
                .Include(o => o.Lines)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            return await context.Orders
                 .Include(o => o.Lines)
                 .Where(o => o.CustomerId == customerId)
                 .ToListAsync(cancellationToken);
        }

        public async Task UpdateAsync(Order entity, CancellationToken cancellationToken = default)
        {
            context.Orders.Update(entity);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
