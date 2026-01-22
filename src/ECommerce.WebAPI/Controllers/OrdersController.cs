using System.Security.Claims;
using ECommerce.Application.Features.Orders.Commands.CreateOrder;
using ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using ECommerce.Application.Features.Orders.Queries.GetOrderById;
using ECommerce.Application.Features.Orders.Queries.GetOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid GetCustomerId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userId!);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] GetOrdersQuery query, CancellationToken cancellationToken)
    {
        // Override customerId for regular users
        var customerId = GetCustomerId();
        var modifiedQuery = query with { CustomerId = customerId };
        
        var result = await _mediator.Send(modifiedQuery, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        if (result == null)
            return NotFound();

        // Verify ownership
        var customerId = GetCustomerId();
        if (result.CustomerId != customerId)
            return Forbid();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var customerId = GetCustomerId();
        var command = new CreateOrderCommand
        {
            CustomerId = customerId,
            ShippingAddressId = request.ShippingAddressId,
            Notes = request.Notes,
            ShippingFirstName = request.ShippingFirstName,
            ShippingLastName = request.ShippingLastName,
            ShippingStreet = request.ShippingStreet,
            ShippingStreet2 = request.ShippingStreet2,
            ShippingCity = request.ShippingCity,
            ShippingState = request.ShippingState,
            ShippingCountry = request.ShippingCountry,
            ShippingZipCode = request.ShippingZipCode,
            ShippingPhone = request.ShippingPhone
        };

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetOrderById), new { id = result.OrderId }, result);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        if (id != command.OrderId)
            return BadRequest("ID mismatch");

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public class CreateOrderRequest
{
    public Guid? ShippingAddressId { get; set; }
    public string? Notes { get; set; }
    public string? ShippingFirstName { get; set; }
    public string? ShippingLastName { get; set; }
    public string? ShippingStreet { get; set; }
    public string? ShippingStreet2 { get; set; }
    public string? ShippingCity { get; set; }
    public string? ShippingState { get; set; }
    public string? ShippingCountry { get; set; }
    public string? ShippingZipCode { get; set; }
    public string? ShippingPhone { get; set; }
}

