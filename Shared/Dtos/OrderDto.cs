namespace Shared.Dtos
{
    public sealed record OrderDto(
        Guid Id,
        decimal TotalAmount,
        string Status,
        DateTime CreatedAt,
        IReadOnlyList<OrderItemDto> Items
    );
}
