namespace Shared.Dtos
{
    public sealed record StockReservationResultDto(
        bool Success,
        string Message,
        int AvailableQuantity
    );
}
