namespace Shared.Events
{
    public sealed record StockReleaseFailedEvent(
        Guid OrderId,
        Guid ProductId,
        int RequestedQuantity,
        int AvailableQuantity,
        string Reason,
        DateTime OccurredAt
    );
}
