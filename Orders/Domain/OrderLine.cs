namespace Orders.Domain
{
    public sealed class OrderLine
    {
        private OrderLine() { } // EF Core

        private OrderLine(Guid productId, int quantity, decimal unitPrice)
        {
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal TotalPrice => Quantity * UnitPrice;

        public static OrderLine Create(Guid productId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));
            if (unitPrice <= 0) throw new ArgumentException("Unit price must be positive", nameof(unitPrice));

            return new OrderLine(productId, quantity, unitPrice);
        }
    }
}
