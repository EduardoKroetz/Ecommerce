using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Interfaces.Repositories;

public interface ISellerRepository
{
    Task<int?> GetIdByUserIdAsync(string userId);
    void Add(Seller seller);
}
