namespace Shared.Events
{
    public sealed record OrderCreatedEvent(
        Guid OrderId,
        Guid CustomerId,
        IReadOnlyList<OrderItemEvent> Items,
        DateTime OccurredAt
    );

    public sealed record OrderItemEvent(
        Guid ProductId,
        int Quantity,
        decimal UnitPrice
    );
}
