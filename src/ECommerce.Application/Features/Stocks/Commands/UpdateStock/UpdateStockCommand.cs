using MediatR;

namespace ECommerce.Application.Features.Stocks.Commands.UpdateStock;

public record UpdateStockCommand : IRequest<bool>
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public int? MinimumQuantity { get; init; }
    public string? WarehouseLocation { get; init; }
}

