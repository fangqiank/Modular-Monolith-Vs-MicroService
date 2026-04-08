namespace Shipping.Api.Domain;

public record Shipment(Guid Id, Guid OrderId, string Address, DateTime CreatedAt)
{
    public bool IsCancelled { get; private set; }

    public void Cancel() => IsCancelled = true;
}
