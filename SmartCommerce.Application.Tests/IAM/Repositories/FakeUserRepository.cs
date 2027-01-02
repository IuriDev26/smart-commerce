using SmartCommerce.Application.Contexts.IAM.Repositories;
using SmartCommerce.Domain.IAM.Entities;

namespace SmartCommerce.Application.Tests.IAM.Repositories;

public class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = [];
    public IReadOnlyCollection<User> Users => _users;
    
    public void Seed(User user) => _users.Add(user);
    
    public Task<bool> ExistsByEmailAsync(string email)
    {
        User? user = _users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user != null);
    }

    public Task AddAsync(User user)
    {
        _users.Add(user);
        return Task.CompletedTask;
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        throw new NotImplementedException();
    }
}