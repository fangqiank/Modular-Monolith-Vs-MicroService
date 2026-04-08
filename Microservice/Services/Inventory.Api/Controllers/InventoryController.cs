using Inventory.Api.Domain;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using Shared.Events;

namespace Inventory.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryController(IProductRepository productRepository) : ControllerBase
{
    [HttpGet("products")]
    [ProducesResponseType<IReadOnlyList<ProductStockDto>>(200)]
    public async Task<IResult> GetAllProducts(CancellationToken cancellationToken)
    {
        var products = await productRepository.FindAsync(_ => true, cancellationToken);
        return Results.Ok(products.Select(p => new ProductStockDto(
            p.Id, p.Name, p.AvailableQuantity, p.ReservedQuantity
        )).ToList());
    }

    [HttpGet("products/{id:guid}")]
    [ProducesResponseType<ProductStockDto>(200)]
    [ProducesResponseType(404)]
    public async Task<IResult> GetProductStock(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null) return Results.NotFound();

        return Results.Ok(new ProductStockDto(
            product.Id, product.Name, product.AvailableQuantity, product.ReservedQuantity
        ));
    }

    [HttpPost("products/{id:guid}/reserve")]
    [ProducesResponseType<StockReservationResultDto>(200)]
    public async Task<IResult> ReserveStock(Guid id, [FromBody] ReserveStockRequest request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Results.Ok(new StockReservationResultDto(false, "Product not found", 0));

        var success = product.ReserveStock(request.Quantity);
        if (success)
        {
            await productRepository.UpdateAsync(product, cancellationToken);
            return Results.Ok(new StockReservationResultDto(true, "Stock reserved successfully", product.AvailableQuantity));
        }

        return Results.Ok(new StockReservationResultDto(false, "Insufficient stock", product.AvailableQuantity));
    }

    [HttpPost("products/{id:guid}/release")]
    [ProducesResponseType(200)]
    public async Task<IResult> ReleaseStock(Guid id, [FromBody] ReserveStockRequest request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null) return Results.NotFound();

        product.ReleaseStock(request.Quantity);
        await productRepository.UpdateAsync(product, cancellationToken);
        return Results.Ok();
    }

    // 微服务特有：通过 HTTP 接收其他服务发布的事件
    [HttpPost("events/order-created")]
    [ProducesResponseType(200)]
    public async Task<IResult> HandleOrderCreated([FromBody] OrderCreatedEvent evt, CancellationToken cancellationToken)
    {
        foreach (var item in evt.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null) continue;

            var success = product.ReserveStock(item.Quantity);
            if (success)
            {
                await productRepository.UpdateAsync(product, cancellationToken);
            }
        }

        return Results.Ok();
    }

    public sealed record ReserveStockRequest(int Quantity);
}
