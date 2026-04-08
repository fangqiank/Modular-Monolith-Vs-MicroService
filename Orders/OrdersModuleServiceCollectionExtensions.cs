using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orders.Domain;
using Orders.Infrastructure;
using Orders.PublicApi;
using Shared.Abstractions;

namespace Orders
{
    public static class OrdersModuleServiceCollectionExtensions
    {
        public static IServiceCollection AddOrdersModule(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<OrdersDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("OrdersDb")));

            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddScoped<IOrderModuleApi, OrderModuleApi>();

            return services;
        }

        public static async Task SeedOrdersModuleAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            await db.Database.EnsureCreatedAsync();

            if (await db.Orders.AnyAsync())
                return;

            var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var laptopId = Guid.Parse("A0000000-0000-0000-0000-000000000001");
            var mouseId = Guid.Parse("A0000000-0000-0000-0000-000000000002");
            var keyboardId = Guid.Parse("A0000000-0000-0000-0000-000000000003");

            var order1 = Order.Create(customerId,
            [
                new OrderItemCommand(laptopId, 2, 5999.00m),
                new OrderItemCommand(mouseId, 2, 199.00m),
            ]);

            var order2 = Order.Create(customerId,
            [
                new OrderItemCommand(keyboardId, 1, 699.00m),
            ]);
            order2.Confirm();

            db.Orders.AddRange(order1, order2);
            await db.SaveChangesAsync();
        }
    }
}
