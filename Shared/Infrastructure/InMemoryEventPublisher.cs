using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Abstractions;

namespace Shared.Infrastructure
{
    public sealed class InMemoryEventPublisher(
        IServiceProvider serviceProvider,
        ILogger<InMemoryEventPublisher> logger
        ) : IEventPublisher
    {
        public async Task PublishAsync<TEvent>(
            TEvent @event,
            CancellationToken cancellationToken = default
            ) where TEvent : class
        {
            logger.LogInformation("Publishing event: {EventType}", typeof(TEvent).Name);

            var handlers = serviceProvider.GetServices<INotificationHandler<TEvent>>();

            foreach (var handler in handlers)
            {
                await handler.HandleAsync(@event, cancellationToken);
            }
        }

        public async Task PublishBatchAsync<TEvent>(
            IEnumerable<TEvent> events,
            CancellationToken cancellationToken = default
            ) where TEvent : class
        {
            foreach (var @event in events)
            {
                await PublishAsync(@event, cancellationToken);
            }
        }
    }
}
