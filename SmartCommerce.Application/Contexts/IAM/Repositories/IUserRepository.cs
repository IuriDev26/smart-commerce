using SmartCommerce.Domain.IAM.Entities;

namespace SmartCommerce.Application.Contexts.IAM.Repositories;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email);
    Task AddAsync(User user);
    Task<User?> GetByEmailAsync(string email);
}