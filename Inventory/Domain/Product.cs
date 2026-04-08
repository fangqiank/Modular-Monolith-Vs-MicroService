namespace Inventory.Domain
{
    public sealed class Product
    {
        private Product() { } // EF Core

        private Product(Guid id, string name, int quantity)
        {
            Id = id;
            Name = name;
            AvailableQuantity = quantity;
            ReservedQuantity = 0;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int AvailableQuantity { get; private set; }
        public int ReservedQuantity { get; private set; }
        public DateTime LastUpdated { get; private set; }

        public static Product Create(Guid id, string name, int initialStock)
        {
            if (initialStock < 0) throw new ArgumentException("Initial stock cannot be negative", nameof(initialStock));

            return new Product(id, name, initialStock);
        }

        public bool ReserveStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));

            if (AvailableQuantity >= quantity)
            {
                AvailableQuantity -= quantity;
                ReservedQuantity += quantity;
                LastUpdated = DateTime.UtcNow;
                return true;
            }

            return false;
        }

        public void ReleaseStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));

            if (ReservedQuantity >= quantity)
            {
                ReservedQuantity -= quantity;
                AvailableQuantity += quantity;
                LastUpdated = DateTime.UtcNow;
            }
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));

            AvailableQuantity += quantity;
            LastUpdated = DateTime.UtcNow;
        }
    }
}
