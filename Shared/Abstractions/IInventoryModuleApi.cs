using Shared.Dtos;

namespace Shared.Abstractions
{
    public interface IInventoryModuleApi : IModuleApi
    {
        Task<ProductStockDto?> GetProductStockAsync(Guid productId, CancellationToken cancellationToken = default);
        Task<StockReservationResultDto> ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
        Task<bool> ReleaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProductStockDto>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    }
}
