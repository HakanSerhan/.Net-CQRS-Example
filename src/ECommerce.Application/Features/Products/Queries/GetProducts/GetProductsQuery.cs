using ECommerce.Application.Common.Behaviors;
using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<PaginatedResult<ProductDto>>, ICacheableQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? CategoryId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public string? SearchTerm { get; init; }
    
    public string CacheKey => $"products_{PageNumber}_{PageSize}_{CategoryId}_{MinPrice}_{MaxPrice}_{SearchTerm}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(5);
}

public class ProductDto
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
    public int AvailableStock { get; set; }
}

