using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.SharedContext;
using SmartCommerce.Infrastructure.Contexts.IAM.Options;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Services;

public class PasswordHasher(IOptions<PasswordHashingOptions> passwordHashing) : IPasswordHasher
{

    private readonly PasswordHashingOptions _passwordHashing = passwordHashing.Value;
    
    public string Hash(string plainTextPassword)
    {
        int iterations = _passwordHashing.Iterations;
        short saltSize = _passwordHashing.SaltSize;
        short outputLength = _passwordHashing.KeySize;
        char splitChar = _passwordHashing.SplitChar;
        
        string password = plainTextPassword + _passwordHashing.PasswordPepper;
        byte[] saltBytes = RandomNumberGenerator.GetBytes(saltSize);
        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            password,
            saltBytes,
            iterations,
            HashAlgorithmName.SHA256,
            outputLength
        );
        
        string hash = Convert.ToBase64String(hashBytes);
        string salt = Convert.ToBase64String(saltBytes);

        return $"{iterations}{splitChar}{salt}{splitChar}{hash}";
    }

    public Result Check(string plainTextPassword, string hash)
    {
        string password = plainTextPassword + _passwordHashing.PasswordPepper;
        char splitChar = _passwordHashing.SplitChar;
        int iterations = _passwordHashing.Iterations;
        short outputLength = _passwordHashing.KeySize;

        string[] parts = hash.Split(splitChar, 3);
        if (parts.Length != 3)
            return PasswordErrors.InvalidHash;

        var hashIterations = Convert.ToInt32(parts[0]);
        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] originalHash = Convert.FromBase64String(parts[2]);

        if (hashIterations != iterations)
            return PasswordErrors.InvalidHash;

        byte[] hashToCheck = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            outputLength
        );
        
        return hashToCheck.SequenceEqual(originalHash) ? Result.Success() : PasswordErrors.InvalidPassword;
    }
}