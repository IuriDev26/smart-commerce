using System.Security.Cryptography;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Shared.Entities;

namespace SmartCommerce.Domain.IAM.Entities;

public class RefreshToken : Entity
{
    public string Token { get; } = string.Empty;
    public Guid UserId { get; }
    public DateTimeOffset IssuedAt { get; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    
    public bool IsRevoked => RevokedAt is not null;

    private RefreshToken(Guid userId, TimeSpan expiresIn, TimeProvider provider)
    {
        DateTimeOffset now = provider.GetUtcNow();
        
        Token = GenerateToken();
        UserId = userId;
        IssuedAt = now;
        ExpiresAt = now.Add(expiresIn);
    }

    private RefreshToken() {}

    public static Result<RefreshToken> Create(Guid userId, TimeSpan expiresIn, TimeProvider provider)
    {
        if (userId == Guid.Empty)
            return RefreshTokenErrors.InvalidId;

        if (expiresIn < TimeSpan.Zero)
            return RefreshTokenErrors.InvalidExpiration;
        
        return new RefreshToken(userId, expiresIn, provider);
    }

    private static string GenerateToken()
    {
        var randomNumber = new byte[64];
        using var generator = RandomNumberGenerator.Create();
        generator.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public void Revoke(TimeProvider provider)
    {
        if (IsRevoked) return;
        RevokedAt = provider.GetUtcNow();    
    }
}