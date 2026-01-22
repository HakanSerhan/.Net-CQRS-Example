using MediatR;

namespace ECommerce.Application.Features.Stocks.Commands.ReserveStock;

public record ReserveStockCommand : IRequest<bool>
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

