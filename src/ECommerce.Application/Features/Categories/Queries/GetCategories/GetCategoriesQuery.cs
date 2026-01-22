using ECommerce.Application.Common.Behaviors;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>, ICacheableQuery
{
    public bool OnlyRoot { get; init; } = false;
    
    public string CacheKey => $"categories_{OnlyRoot}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

