using Inventory.Domain;
using Inventory.PublicApi;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Inventory.Infrastructure
{
    internal sealed class ProductRepository(InventoryDbContext context) : IProductRepository
    {
        public async Task AddAsync(Product entity, CancellationToken cancellationToken = default)
        {
            await context.Products.AddAsync(entity, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
        {
            context.Products.Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> FindAsync(Expression<Func<Product, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await context.Products.Where(predicate).ToListAsync(cancellationToken);
        }

        public async ValueTask<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.Products.FindAsync([id], cancellationToken);
        }

        public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
        {
            return await context.Products.FirstOrDefaultAsync(p => p.Name == sku, cancellationToken);
        }

        public async Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
        {
            context.Products.Update(entity);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
