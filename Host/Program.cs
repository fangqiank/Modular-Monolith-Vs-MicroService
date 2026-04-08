using Inventory;
using Orders;
using Scalar.AspNetCore;
using Shared.Abstractions;
using Shared.Infrastructure;
using Shipping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IEventPublisher, InMemoryEventPublisher>();

builder.Services.AddOrdersModule(builder.Configuration);
builder.Services.AddInventoryModule(builder.Configuration);
builder.Services.AddShippingModule(builder.Configuration);

var assemblies = AppDomain.CurrentDomain.GetAssemblies()
    .Where(a => a.FullName?.Contains("ModularMonolith") == true)
    .ToArray();

builder.Services.Scan(scan => scan
    .FromAssemblies(assemblies)
    .AddClasses(classes => classes.AssignableTo(typeof(INotificationHandler<>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());

var app = builder.Build();

// Seed databases
await InventoryModuleServiceCollectionExtensions.SeedInventoryModuleAsync(app.Services);
await OrdersModuleServiceCollectionExtensions.SeedOrdersModuleAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
