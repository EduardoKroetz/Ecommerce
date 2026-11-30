using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<int?> GetIdByUserIdAsync(string userId);
    void Add(Customer customer);
}
