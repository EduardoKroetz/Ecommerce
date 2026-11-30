using Ecommerce.Application.Interfaces.Repositories;
using Ecommerce.Domain.Entities;
using Ecommerce.Infra.Data;
using Ecommerce.Infra.Services;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infra.Repositories;

internal sealed class CustomerRepository(AppDbContext dbContext, ICancellationTokenProvider cancellationTokenProvider) : ICustomerRepository
{
    // Only the id: the login reads it for the token claims, without loading the entity
    public async Task<int?> GetIdByUserIdAsync(string userId)
    {
        return await dbContext.Customers
            .Where(c => c.UserId == userId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(cancellationTokenProvider.Token);
    }

    public void Add(Customer customer) => dbContext.Customers.Add(customer);
}
