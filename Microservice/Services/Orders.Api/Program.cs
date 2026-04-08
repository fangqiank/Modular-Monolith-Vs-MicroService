using Microsoft.EntityFrameworkCore;
using Orders.Api.Domain;
using Orders.Api.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient("Inventory");

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("OrdersDb")));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 种子数据
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Orders.AnyAsync())
    {
        var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var laptopId = Guid.Parse("A0000000-0000-0000-0000-000000000001");
        var mouseId = Guid.Parse("A0000000-0000-0000-0000-000000000002");
        var keyboardId = Guid.Parse("A0000000-0000-0000-0000-000000000003");

        var order1 = Order.Create(customerId,
        [
            new(laptopId, 2, 5999.00m),
            new(mouseId, 2, 199.00m),
        ]);

        var order2 = Order.Create(customerId,
        [
            new(keyboardId, 1, 699.00m),
        ]);
        order2.Confirm();

        db.Orders.AddRange(order1, order2);
        await db.SaveChangesAsync();
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
