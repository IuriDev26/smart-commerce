using SmartCommerce.Application.Contexts.IAM.Models;
using SmartCommerce.Application.Contexts.IAM.Services;
using SmartCommerce.Domain.IAM.Entities;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Services;

public class JwtTokenService : ITokenService
{
    public AccessToken GenerateAccessToken(User user)
    {
        throw new NotImplementedException();
    }

    public RefreshToken GenerateRefreshToken(User user)
    {
        throw new NotImplementedException();
    }
}