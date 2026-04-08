namespace Shared.Abstractions
{
    public interface INotificationHandler<in TEvent> where TEvent : class
    {
        Task HandleAsync(TEvent notification, CancellationToken cancellationToken);
    }
}
