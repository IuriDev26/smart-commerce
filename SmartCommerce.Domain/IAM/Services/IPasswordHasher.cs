using SmartCommerce.Domain.SharedContext;

namespace SmartCommerce.Domain.IAM.Services;

public interface IPasswordHasher
{
    string Hash(string plainTextPassword);
    Result Check(string plainTextPassword, string hash);
}