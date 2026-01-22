using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<Product?> GetProductWithStockAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Product> Products, int TotalCount)> GetProductsPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? categoryId = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
}

