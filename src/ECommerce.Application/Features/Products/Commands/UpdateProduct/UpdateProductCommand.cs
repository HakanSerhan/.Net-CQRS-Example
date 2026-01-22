using MediatR;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<bool>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? SKU { get; init; }
    public decimal Price { get; init; }
    public decimal? DiscountPrice { get; init; }
    public string? ImageUrl { get; init; }
    public Guid CategoryId { get; init; }
    public bool IsActive { get; init; }
    public bool IsFeatured { get; init; }
}

