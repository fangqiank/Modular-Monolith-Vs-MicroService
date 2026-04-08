using Orders.Domain;
using Shared.Abstractions;
using Shared.Dtos;
using Shared.Events;

namespace Orders.PublicApi
{
    internal class OrderModuleApi(
        IOrderRepository orderRepository,
        IEventPublisher eventPublisher
    ) : IOrderModuleApi
    {
        public async Task<bool> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order is null)
                return false;

            order.Cancel();
            await orderRepository.UpdateAsync(order, cancellationToken);
            return true;
        }

        public async Task<Guid> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
        {
            var order = Order.Create(command.CustomerId, command.Items);
            await orderRepository.AddAsync(order, cancellationToken);

            await eventPublisher.PublishAsync(new OrderCreatedEvent(
                order.Id,
                order.CustomerId,
                order.Lines.Select(l => new OrderItemEvent(l.ProductId, l.Quantity, l.UnitPrice)).ToList(),
                DateTime.UtcNow
            ), cancellationToken);

            return order.Id;
        }

        public async Task<OrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);

            if (order is null)
                return null;

            return new OrderDto(
                order.Id,
                order.TotalAmount,
                order.Status.ToString(),
                order.CreatedAt,
                order.Lines.Select(l => new OrderItemDto(l.ProductId, string.Empty, l.Quantity, l.UnitPrice)).ToList()
            );
        }

        public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
        {
            var orders = await orderRepository.FindAsync(_ => true, cancellationToken);
            return orders.Select(o => new OrderDto(
                o.Id,
                o.TotalAmount,
                o.Status.ToString(),
                o.CreatedAt,
                o.Lines.Select(l => new OrderItemDto(l.ProductId, string.Empty, l.Quantity, l.UnitPrice)).ToList()
            )).ToList();
        }
    }
}
