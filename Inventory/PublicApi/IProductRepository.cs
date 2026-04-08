using Inventory.Domain;
using Shared.Abstractions;

namespace Inventory.PublicApi
{
    public interface IProductRepository : IRepository<Product, Guid>
    {
        Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    }
}
