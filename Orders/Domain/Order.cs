using Shared.Abstractions;

namespace Orders.Domain
{
    public sealed class Order
    {
        private readonly List<OrderLine> _lines = [];

        private Order() { } // EF Core

        private Order(Guid id, Guid customerId)
        {
            Id = id;
            CustomerId = customerId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public decimal TotalAmount => _lines.Sum(l => l.TotalPrice);

        public static Order Create(Guid customerId, IReadOnlyList<OrderItemCommand> items)
        {
            var order = new Order(Guid.NewGuid(), customerId);

            foreach (var item in items)
            {
                order._lines.Add(OrderLine.Create(item.ProductId, item.Quantity, item.UnitPrice));
            }

            return order;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Shipped)
                throw new InvalidOperationException("Cannot cancel shipped order");

            Status = OrderStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be confirmed");

            Status = OrderStatus.Confirmed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Ship()
        {
            if (Status != OrderStatus.Confirmed)
                throw new InvalidOperationException("Only confirmed orders can be shipped");

            Status = OrderStatus.Shipped;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Cancelled
    }
}



