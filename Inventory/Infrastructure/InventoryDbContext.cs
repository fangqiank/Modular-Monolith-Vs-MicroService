using Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure
{
    public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(p => p.AvailableQuantity)
                    .IsRequired();

                entity.Property(p => p.ReservedQuantity)
                    .IsRequired();

                entity.Property(p => p.LastUpdated)
                    .IsRequired();

                entity.HasIndex(p => p.Name).IsUnique();
            });
        }
    }
}
