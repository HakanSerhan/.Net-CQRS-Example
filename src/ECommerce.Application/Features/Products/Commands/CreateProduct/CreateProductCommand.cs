using MediatR;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? SKU { get; init; }
    public decimal Price { get; init; }
    public decimal? DiscountPrice { get; init; }
    public string? ImageUrl { get; init; }
    public Guid CategoryId { get; init; }
    public bool IsActive { get; init; } = true;
    public bool IsFeatured { get; init; }
    public int InitialStock { get; init; }
}

