namespace Shared.Events
{
    public sealed record StockReservedEvent(
        Guid OrderId,
        Guid ProductId,
        int Quantity,
        DateTime OccurredAt
    );
}
