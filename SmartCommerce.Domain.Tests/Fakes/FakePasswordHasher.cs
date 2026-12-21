using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Domain.Tests.Fakes;

public sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string plainTextPassword) => $"HASHED_{plainTextPassword}";

    public Result Check(string plainTextPassword, string hash) =>
        hash == Hash(plainTextPassword)
            ? Result.Success()
            : PasswordErrors.InvalidPassword;
}
