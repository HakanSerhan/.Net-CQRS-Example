using MediatR;

namespace ECommerce.Application.Features.Stocks.Queries.GetStockByProductId;

public record GetStockByProductIdQuery(Guid ProductId) : IRequest<StockDto?>;

public class StockDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int MinimumQuantity { get; set; }
    public bool IsLowStock { get; set; }
    public string? WarehouseLocation { get; set; }
    public DateTime LastRestockedAt { get; set; }
}

