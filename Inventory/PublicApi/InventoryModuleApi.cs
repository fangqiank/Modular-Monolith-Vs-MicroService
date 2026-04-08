using Shared.Abstractions;
using Shared.Dtos;

namespace Inventory.PublicApi
{
    internal sealed class InventoryModuleApi(IProductRepository productRepository)
        : IInventoryModuleApi
    {
        public async Task<ProductStockDto?> GetProductStockAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            var product = await productRepository.GetByIdAsync(productId, cancellationToken);
            if (product is null)
                return null;

            return new ProductStockDto(
                product.Id,
                product.Name,
                product.AvailableQuantity,
                product.ReservedQuantity
            );
        }

        public async Task<bool> ReleaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
        {
            var product = await productRepository.GetByIdAsync(productId, cancellationToken);
            if (product is null)
                return false;

            product.ReleaseStock(quantity);
            await productRepository.UpdateAsync(product, cancellationToken);
            return true;
        }

        public async Task<StockReservationResultDto> ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
        {
            var product = await productRepository.GetByIdAsync(productId, cancellationToken);
            if (product is null)
                return new StockReservationResultDto(false, "Product not found", 0);

            var success = product.ReserveStock(quantity);
            if (success)
            {
                await productRepository.UpdateAsync(product, cancellationToken);
                return new StockReservationResultDto(true, "Stock reserved successfully", product.AvailableQuantity);
            }

            return new StockReservationResultDto(false, "Insufficient stock", product.AvailableQuantity);
        }

        public async Task<IReadOnlyList<ProductStockDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            var products = await productRepository.FindAsync(_ => true, cancellationToken);
            return products.Select(p => new ProductStockDto(
                p.Id,
                p.Name,
                p.AvailableQuantity,
                p.ReservedQuantity
            )).ToList();
        }
    }
}
