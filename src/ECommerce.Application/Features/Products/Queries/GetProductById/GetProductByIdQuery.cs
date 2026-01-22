using ECommerce.Application.Common.Behaviors;
using ECommerce.Application.Features.Stocks.Queries.GetStockByProductId;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDetailDto?>, ICacheableQuery
{
    public string CacheKey => $"product_{Id}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(10);
}

public class ProductDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SKU { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public string? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; }
    public StockDto? Stock { get; set; }
}

