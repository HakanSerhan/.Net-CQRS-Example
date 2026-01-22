using ECommerce.Application.Features.Stocks.Commands.ReserveStock;
using ECommerce.Application.Features.Stocks.Commands.UpdateStock;
using ECommerce.Application.Features.Stocks.Queries.GetStockByProductId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IMediator _mediator;

    public StocksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("product/{productId:guid}")]
    public async Task<IActionResult> GetStockByProductId(Guid productId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStockByProductIdQuery(productId), cancellationToken);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateStock([FromBody] UpdateStockCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("reserve")]
    [Authorize]
    public async Task<IActionResult> ReserveStock([FromBody] ReserveStockCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new { Success = result });
    }
}

