using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IAddressRepository : IRepository<Address>
{
    Task<IReadOnlyList<Address>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Address?> GetDefaultAddressAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task SetDefaultAddressAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken = default);
}

