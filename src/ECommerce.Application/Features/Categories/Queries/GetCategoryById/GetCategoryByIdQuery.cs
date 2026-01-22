using ECommerce.Application.Common.Behaviors;
using ECommerce.Application.Features.Categories.Queries.GetCategories;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDetailDto?>, ICacheableQuery
{
    public string CacheKey => $"category_{Id}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}

public class CategoryDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public IReadOnlyList<CategoryDto> SubCategories { get; set; } = new List<CategoryDto>();
}

