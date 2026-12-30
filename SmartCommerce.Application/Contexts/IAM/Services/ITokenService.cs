using SmartCommerce.Application.Contexts.IAM.Models;
using SmartCommerce.Domain.IAM.Entities;

namespace SmartCommerce.Application.Contexts.IAM.Services;

public interface ITokenService
{
    AccessToken GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(User user);
}