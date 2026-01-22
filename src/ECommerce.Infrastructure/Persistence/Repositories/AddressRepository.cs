using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class AddressRepository : BaseRepository<Address>, IAddressRepository
{
    public AddressRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Address>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.IsDefault)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Address?> GetDefaultAddressAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.IsDefault, cancellationToken);
    }

    public async Task SetDefaultAddressAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken = default)
    {
        var addresses = await _dbSet
            .Where(x => x.CustomerId == customerId)
            .ToListAsync(cancellationToken);

        foreach (var address in addresses)
        {
            address.IsDefault = address.Id == addressId;
            address.UpdatedAt = DateTime.UtcNow;
        }
    }
}

