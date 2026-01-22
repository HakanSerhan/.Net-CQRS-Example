using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Category>> GetRootCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Products)
            .Where(x => x.ParentCategoryId == null && x.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetSubCategoriesAsync(Guid parentId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Products)
            .Where(x => x.ParentCategoryId == parentId && x.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetCategoryWithProductsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Products.Where(p => p.IsActive))
            .Include(x => x.SubCategories)
            .FirstOrDefaultAsync(x => x.Id == categoryId, cancellationToken);
    }

    public async Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(x => x.CategoryId == categoryId && x.IsActive, cancellationToken);
    }
}

