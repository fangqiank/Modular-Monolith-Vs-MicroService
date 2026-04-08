using Microsoft.Extensions.Logging;
using Shared.Abstractions;
using Shared.Events;

namespace Inventory.Handler
{
    internal sealed class OrderCreatedHandler(
        IInventoryModuleApi inventoryApi,
        ILogger<OrderCreatedHandler> logger
        ) : INotificationHandler<OrderCreatedEvent>
    {
        public async Task HandleAsync(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling OrderCreatedEvent for Order {OrderId}", notification.OrderId);

            foreach (var item in notification.Items)
            {
                var result = await inventoryApi.ReserveStockAsync(item.ProductId, item.Quantity, cancellationToken);

                if (!result.Success)
                {
                    logger.LogWarning(
                        "Failed to reserve stock for Product {ProductId}: {Message}",
                        item.ProductId,
                        result.Message);

                    // 这里可以发布库存不足事件或重试
                }
            }
        }
    }
}
