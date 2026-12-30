using SmartCommerce.Domain.IAM.Entities;

namespace SmartCommerce.Application.Contexts.IAM.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByUserId(Guid userId);
    Task<RefreshToken?> GetByRefreshToken(string refreshToken);
    Task AddAsync(RefreshToken refreshToken);
}