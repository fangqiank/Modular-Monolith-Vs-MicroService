using Microsoft.AspNetCore.Mvc;
using Shared.Abstractions;
using Shared.Dtos;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderModuleApi orderApi) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<OrderDto>>(200)]
        public async Task<IResult> GetAllOrders(CancellationToken cancellationToken)
        {
            var orders = await orderApi.GetAllOrdersAsync(cancellationToken);
            return Results.Ok(orders);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<OrderDto>(200)]
        [ProducesResponseType(404)]
        public async Task<IResult> GetOrder(Guid id, CancellationToken cancellationToken)
        {
            var order = await orderApi.GetOrderAsync(id, cancellationToken);
            return order is null ? Results.NotFound() : Results.Ok(order);
        }

        [HttpPost]
        [ProducesResponseType<Guid>(201)]
        public async Task<IResult> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
        {
            var orderId = await orderApi.CreateOrderAsync(command, cancellationToken);
            return Results.Created($"/api/orders/{orderId}", orderId);
        }

        [HttpPost("{id:guid}/cancel")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<IResult> CancelOrder(Guid id, CancellationToken cancellationToken)
        {
            var success = await orderApi.CancelOrderAsync(id, cancellationToken);
            return success ? Results.NoContent() : Results.BadRequest();
        }
    }
}
