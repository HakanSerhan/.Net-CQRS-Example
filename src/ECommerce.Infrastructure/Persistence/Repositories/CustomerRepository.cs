using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower(), cancellationToken);
    }

    public async Task<Customer?> GetCustomerWithAddressesAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Addresses)
            .FirstOrDefaultAsync(x => x.Id == customerId, cancellationToken);
    }

    public async Task<Customer?> GetCustomerWithOrdersAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Orders)
            .FirstOrDefaultAsync(x => x.Id == customerId, cancellationToken);
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeCustomerId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(x => x.Email.ToLower() == email.ToLower());
        
        if (excludeCustomerId.HasValue)
            query = query.Where(x => x.Id != excludeCustomerId.Value);

        return !await query.AnyAsync(cancellationToken);
    }
}

