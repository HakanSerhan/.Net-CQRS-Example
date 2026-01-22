using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class StockRepository : BaseRepository<Stock>, IStockRepository
{
    public StockRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
    }

    public async Task<IReadOnlyList<Stock>> GetLowStockItemsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Product)
            .Where(x => x.Quantity - x.ReservedQuantity <= x.MinimumQuantity)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _dbSet.FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        if (stock == null || stock.Quantity - stock.ReservedQuantity < quantity)
            return false;

        stock.ReservedQuantity += quantity;
        stock.UpdatedAt = DateTime.UtcNow;
        return true;
    }

    public async Task<bool> ReleaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _dbSet.FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        if (stock == null || stock.ReservedQuantity < quantity)
            return false;

        stock.ReservedQuantity -= quantity;
        stock.UpdatedAt = DateTime.UtcNow;
        return true;
    }

    public async Task<bool> ConfirmStockReservationAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _dbSet.FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        if (stock == null || stock.ReservedQuantity < quantity)
            return false;

        stock.Quantity -= quantity;
        stock.ReservedQuantity -= quantity;
        stock.UpdatedAt = DateTime.UtcNow;
        return true;
    }
}

