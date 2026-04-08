using Shared.Abstractions;

namespace Shipping.PublicApi
{
    public interface IShippingModuleApi : IModuleApi
    {
        Task<Guid> CreateShipmentAsync(Guid orderId, string address, CancellationToken cancellationToken = default);
        Task<bool> CancelShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default);
    }
}
