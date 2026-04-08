using Inventory.Domain;
using Inventory.Handler;
using Inventory.Infrastructure;
using Inventory.PublicApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Abstractions;
using Shared.Events;

namespace Inventory
{
    public static class InventoryModuleServiceCollectionExtensions
    {
        public static IServiceCollection AddInventoryModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<InventoryDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("InventoryDb")));

            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddScoped<IInventoryModuleApi, InventoryModuleApi>();

            services.AddScoped<INotificationHandler<OrderCreatedEvent>, OrderCreatedHandler>();

            return services;
        }

        public static async Task SeedInventoryModuleAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
            await db.Database.EnsureCreatedAsync();

            if (await db.Products.AnyAsync())
                return;

            var products = new[]
            {
                Product.Create(Guid.Parse("A0000000-0000-0000-0000-000000000001"), "Laptop", 100),
                Product.Create(Guid.Parse("A0000000-0000-0000-0000-000000000002"), "Mouse", 500),
                Product.Create(Guid.Parse("A0000000-0000-0000-0000-000000000003"), "Keyboard", 300),
                Product.Create(Guid.Parse("A0000000-0000-0000-0000-000000000004"), "Monitor", 80),
                Product.Create(Guid.Parse("A0000000-0000-0000-0000-000000000005"), "Headset", 200),
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
        }
    }
}
