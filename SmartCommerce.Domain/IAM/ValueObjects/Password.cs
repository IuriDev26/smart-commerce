using System.Security.Cryptography;
using System.Text.RegularExpressions;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.SharedContext;
using SmartCommerce.Domain.SharedContext.ValueObjects;

namespace SmartCommerce.Domain.IAM.ValueObjects;

public partial record Password : ValueObject
{
    public string Hash { get; } = string.Empty;

    private const string Regex = "^(?=.*[A-Z])(?=.*\\d)(?=.*[\\W_]).{8,}$";

    private Password(){ }
    
    private Password(string hash)
    {
        Hash = hash;
    }

    public static Result<Password> Create(string plainTextPassword, IPasswordHasher hasher)
    {
        if (string.IsNullOrWhiteSpace(plainTextPassword))
            return PasswordErrors.EmptyPassword;
        
        if (!PasswordRegex().IsMatch(plainTextPassword))
            return PasswordErrors.InvalidFormat;

        string hash = hasher.Hash(plainTextPassword);
        return new Password(hash);
    }
    
    public Result CheckPassword(string plainTextPassword, IPasswordHasher hasher)
        => hasher.Check(plainTextPassword, Hash);
    
    [GeneratedRegex(Regex)]
    private static partial Regex PasswordRegex();

}