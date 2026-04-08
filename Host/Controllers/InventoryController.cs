using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Abstractions;
using Shared.Dtos;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController(IInventoryModuleApi inventoryApi) : ControllerBase
    {
        [HttpGet("products")]
        [ProducesResponseType<IReadOnlyList<ProductStockDto>>(200)]
        public async Task<IResult> GetAllProducts(CancellationToken cancellationToken)
        {
            var products = await inventoryApi.GetAllProductsAsync(cancellationToken);
            return Results.Ok(products);
        }

        [HttpGet("products/{id:guid}")]
        [ProducesResponseType<ProductStockDto>(200)]
        [ProducesResponseType(404)]
        public async Task<IResult> GetProductStock(Guid id, CancellationToken cancellationToken)
        {
            var stock = await inventoryApi.GetProductStockAsync(id, cancellationToken);
            return stock is null ? Results.NotFound() : Results.Ok(stock);
        }

        [HttpPost("products/{id:guid}/reserve")]
        [ProducesResponseType<StockReservationResultDto>(200)]
        public async Task<IResult> ReserveStock(Guid id, [FromBody] ReserveStockRequest request, CancellationToken cancellationToken)
        {
            var result = await inventoryApi.ReserveStockAsync(id, request.Quantity, cancellationToken);
            return Results.Ok(result);
        }

        public sealed record ReserveStockRequest(int Quantity);
    }
}
