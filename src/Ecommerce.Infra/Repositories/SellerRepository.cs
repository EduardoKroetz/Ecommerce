using Ecommerce.Application.Interfaces.Repositories;
using Ecommerce.Domain.Entities;
using Ecommerce.Infra.Data;
using Ecommerce.Infra.Services;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infra.Repositories;

internal sealed class SellerRepository(AppDbContext dbContext, ICancellationTokenProvider cancellationTokenProvider) : ISellerRepository
{
    // Only the id: the login reads it for the token claims, without loading the entity
    public async Task<int?> GetIdByUserIdAsync(string userId)
    {
        return await dbContext.Sellers
            .Where(s => s.UserId == userId)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationTokenProvider.Token);
    }

    public void Add(Seller seller) => dbContext.Sellers.Add(seller);
}
