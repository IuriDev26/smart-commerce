using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Domain.IAM.Services;

public interface IPasswordHasher
{
    string Hash(string plainTextPassword);
    Result Check(string plainTextPassword, string hash);
}