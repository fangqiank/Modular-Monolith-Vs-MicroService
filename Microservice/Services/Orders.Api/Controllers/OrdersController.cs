using Microsoft.AspNetCore.Mvc;
using Orders.Api.Domain;
using Shared.Dtos;
using Shared.Events;

namespace Orders.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(
    IOrderRepository orderRepository,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OrderDto>>(200)]
    public async Task<IResult> GetAllOrders(CancellationToken cancellationToken)
    {
        var orders = await orderRepository.FindAsync(_ => true, cancellationToken);
        return Results.Ok(orders.Select(o => new OrderDto(
            o.Id,
            o.TotalAmount,
            o.Status.ToString(),
            o.CreatedAt,
            o.Lines.Select(l => new OrderItemDto(l.ProductId, string.Empty, l.Quantity, l.UnitPrice)).ToList()
        )).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<OrderDto>(200)]
    [ProducesResponseType(404)]
    public async Task<IResult> GetOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null) return Results.NotFound();

        return Results.Ok(new OrderDto(
            order.Id,
            order.TotalAmount,
            order.Status.ToString(),
            order.CreatedAt,
            order.Lines.Select(l => new OrderItemDto(l.ProductId, string.Empty, l.Quantity, l.UnitPrice)).ToList()
        ));
    }

    [HttpPost]
    [ProducesResponseType<Guid>(201)]
    public async Task<IResult> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = Order.Create(command.CustomerId, command.Items);
        await orderRepository.AddAsync(order, cancellationToken);

        // 微服务：通过 HTTP 发布事件到 Inventory 服务
        var inventoryBaseUrl = configuration["ServiceUrls:InventoryApi"];
        var client = httpClientFactory.CreateClient("Inventory");
        await client.PostAsJsonAsync($"{inventoryBaseUrl}/api/inventory/events/order-created", new OrderCreatedEvent(
            order.Id,
            order.CustomerId,
            order.Lines.Select(l => new OrderItemEvent(l.ProductId, l.Quantity, l.UnitPrice)).ToList(),
            DateTime.UtcNow
        ), cancellationToken);

        return Results.Created($"/api/orders/{order.Id}", order.Id);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IResult> CancelOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null) return Results.BadRequest();

        order.Cancel();
        await orderRepository.UpdateAsync(order, cancellationToken);
        return Results.NoContent();
    }
}
