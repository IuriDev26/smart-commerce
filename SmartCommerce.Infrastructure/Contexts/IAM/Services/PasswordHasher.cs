using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Infrastructure.Contexts.IAM.Options;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Services;

public class PasswordHasher(IOptions<PasswordHashingOptions> passwordHashing) : IPasswordHasher
{

    private readonly PasswordHashingOptions _passwordHashing = passwordHashing.Value;
    
    public string Hash(string plainTextPassword)
    {
        var iterations = _passwordHashing.Iterations;
        var saltSize = _passwordHashing.SaltSize;
        var outputLength = _passwordHashing.KeySize;
        var splitChar = _passwordHashing.SplitChar;
        
        var password = plainTextPassword + _passwordHashing.PasswordPepper;
        var saltBytes = RandomNumberGenerator.GetBytes(saltSize);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            password,
            saltBytes,
            iterations,
            HashAlgorithmName.SHA256,
            outputLength
        );
        
        var hash = Convert.ToBase64String(hashBytes);
        var salt = Convert.ToBase64String(saltBytes);

        return $"{iterations}{splitChar}{salt}{splitChar}{hash}";
    }

    public Result Check(string plainTextPassword, string hash)
    {
        var password = plainTextPassword + _passwordHashing.PasswordPepper;
        var splitChar = _passwordHashing.SplitChar;
        var iterations = _passwordHashing.Iterations;
        var outputLength = _passwordHashing.KeySize;

        var parts = hash.Split(splitChar, 3);
        if (parts.Length != 3)
            return PasswordErrors.InvalidHash;

        var hashIterations = Convert.ToInt32(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var originalHash = Convert.FromBase64String(parts[2]);

        if (hashIterations != iterations)
            return PasswordErrors.InvalidHash;

        var hashToCheck = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            outputLength
        );
        
        return hashToCheck.SequenceEqual(originalHash) ? Result.Success() : PasswordErrors.InvalidPassword;
    }
}