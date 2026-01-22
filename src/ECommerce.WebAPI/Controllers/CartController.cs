using System.Security.Claims;
using ECommerce.Application.Features.Carts.Commands.AddToCart;
using ECommerce.Application.Features.Carts.Commands.RemoveFromCart;
using ECommerce.Application.Features.Carts.Commands.UpdateCartItem;
using ECommerce.Application.Features.Carts.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid GetCustomerId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userId!);
    }

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var customerId = GetCustomerId();
        var result = await _mediator.Send(new GetCartQuery(customerId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
    {
        var customerId = GetCustomerId();
        var command = new AddToCartCommand
        {
            CustomerId = customerId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };
        
        await _mediator.Send(command, cancellationToken);
        return Ok(new { Message = "Item added to cart" });
    }

    [HttpPut("items/{cartItemId:guid}")]
    public async Task<IActionResult> UpdateCartItem(Guid cartItemId, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        var customerId = GetCustomerId();
        var command = new UpdateCartItemCommand
        {
            CustomerId = customerId,
            CartItemId = cartItemId,
            Quantity = request.Quantity
        };
        
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveFromCart(Guid cartItemId, CancellationToken cancellationToken)
    {
        var customerId = GetCustomerId();
        var command = new RemoveFromCartCommand
        {
            CustomerId = customerId,
            CartItemId = cartItemId
        };
        
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public class AddToCartRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemRequest
{
    public int Quantity { get; set; }
}

