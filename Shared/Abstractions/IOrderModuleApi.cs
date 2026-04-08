using Shared.Dtos;

namespace Shared.Abstractions
{
    public interface IOrderModuleApi : IModuleApi
    {
        Task<OrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
        Task<Guid> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken = default);
        Task<bool> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    }

    public sealed record CreateOrderCommand(
        Guid CustomerId,
        IReadOnlyList<OrderItemCommand> Items
    );

    public sealed record OrderItemCommand(
        Guid ProductId,
        int Quantity,
        decimal UnitPrice
    );
}
