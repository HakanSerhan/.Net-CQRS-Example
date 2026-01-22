using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IStockRepository : IRepository<Stock>
{
    Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Stock>> GetLowStockItemsAsync(CancellationToken cancellationToken = default);
    Task<bool> ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
    Task<bool> ReleaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
    Task<bool> ConfirmStockReservationAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
}

