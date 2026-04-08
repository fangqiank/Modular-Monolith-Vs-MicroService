namespace Shared.Dtos
{
    public sealed record ProductStockDto(
        Guid ProductId,
        string ProductName,
        int AvailableQuantity,
        int ReservedQuantity
    );
}
