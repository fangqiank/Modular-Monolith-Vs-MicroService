using Microsoft.EntityFrameworkCore;
using Orders.Domain;

namespace Orders.Infrastructure
{
    public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options)
        : DbContext(options)
    {
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.Property(o => o.CustomerId).IsRequired();

                entity.Property(o => o.Status)
                    .HasConversion<string>()
                    .HasMaxLength(50);

                entity.Property(o => o.CreatedAt)
                    .IsRequired();

                entity.Property(o => o.UpdatedAt)
                    .IsRequired(false);

                entity.OwnsMany(o => o.Lines, line =>
                {
                    line.WithOwner().HasForeignKey("OrderId");
                    line.Property<Guid>("OrderId");
                    line.Property(l => l.ProductId).IsRequired();
                    line.Property(l => l.Quantity).IsRequired();
                    line.Property(l => l.UnitPrice).HasPrecision(18, 2);
                    line.HasKey("OrderId", "ProductId");
                });

                entity.HasIndex(o => o.CustomerId);
                entity.HasIndex(o => o.Status);
            });
        }
    }
}
