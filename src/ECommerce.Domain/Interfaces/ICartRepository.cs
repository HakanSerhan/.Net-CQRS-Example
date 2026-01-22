using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Cart?> GetCartWithItemsAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task ClearCartAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<CartItem?> GetCartItemAsync(Guid cartId, Guid productId, CancellationToken cancellationToken = default);
}

