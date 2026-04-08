using Inventory.Api.Domain;
using Inventory.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("InventoryDb")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 种子数据
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Products.AnyAsync())
    {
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

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
