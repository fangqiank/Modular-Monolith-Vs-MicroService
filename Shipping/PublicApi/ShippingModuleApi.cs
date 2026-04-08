namespace Shipping.PublicApi
{
    internal sealed class ShippingModuleApi : IShippingModuleApi
    {
        private readonly Dictionary<Guid, Shipment> _shipments = [];
        public Task<bool> CancelShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default)
        {
            if (_shipments.TryGetValue(shipmentId, out var shipment))
            {
                shipment.Cancel();
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<Guid> CreateShipmentAsync(Guid orderId, string address, CancellationToken cancellationToken = default)
        {
            var shipmentId = Guid.NewGuid();
            _shipments[shipmentId] = new Shipment(shipmentId, orderId, address, DateTime.UtcNow);
            return Task.FromResult(shipmentId);
        }
    }

    public record Shipment(Guid Id, Guid OrderId, string Address, DateTime CreatedAt)
    {
        public bool IsCancelled { get; private set; }

        public void Cancel() => IsCancelled = true;
    }
}
