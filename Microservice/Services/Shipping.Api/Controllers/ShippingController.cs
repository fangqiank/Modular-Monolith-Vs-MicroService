using Microsoft.AspNetCore.Mvc;
using Shipping.Api.Domain;

namespace Shipping.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippingController
{
    private readonly Dictionary<Guid, Shipment> _shipments = [];

    [HttpGet]
    public IResult GetAll()
    {
        return Results.Ok(_shipments.Values.ToList());
    }

    [HttpGet("{id:guid}")]
    public IResult GetShipment(Guid id)
    {
        if (_shipments.TryGetValue(id, out var shipment))
            return Results.Ok(shipment);
        return Results.NotFound();
    }

    [HttpPost]
    public IResult CreateShipment([FromBody] CreateShipmentRequest request)
    {
        var shipmentId = Guid.NewGuid();
        var shipment = new Shipment(shipmentId, request.OrderId, request.Address, DateTime.UtcNow);
        _shipments[shipmentId] = shipment;
        return Results.Created($"/api/shipping/{shipmentId}", shipment);
    }

    [HttpPost("{id:guid}/cancel")]
    public IResult CancelShipment(Guid id)
    {
        if (_shipments.TryGetValue(id, out var shipment))
        {
            shipment.Cancel();
            return Results.Ok(shipment);
        }
        return Results.NotFound();
    }
}

public record CreateShipmentRequest(Guid OrderId, string Address);
