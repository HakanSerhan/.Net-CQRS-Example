using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.Stock)
            .Where(x => x.CategoryId == categoryId && x.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.Stock)
            .Where(x => x.IsFeatured && x.IsActive)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.Stock)
            .Where(x => x.IsActive && 
                (x.Name.ToLower().Contains(searchTerm.ToLower()) || 
                 (x.Description != null && x.Description.ToLower().Contains(searchTerm.ToLower()))))
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetProductWithStockAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.Stock)
            .FirstOrDefaultAsync(x => x.Id == productId, cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Products, int TotalCount)> GetProductsPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(x => x.Category)
            .Include(x => x.Stock)
            .Where(x => x.IsActive)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(x => x.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(x => x.Price <= maxPrice.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(x => x.Name.ToLower().Contains(searchTerm.ToLower()));

        var totalCount = await query.CountAsync(cancellationToken);

        var products = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (products, totalCount);
    }
}

