using SmartCommerce.Application.Contexts.IAM.Models;
using SmartCommerce.Application.Contexts.IAM.Repositories;
using SmartCommerce.Application.Contexts.IAM.Services;
using SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser.Models;
using SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser;

public class Handler(
    IUserRepository userRepository, 
    IPasswordHasher hasher,
    IRefreshTokenRepository refreshTokenRepository,
    ITokenService tokenService
) : IHandler<Command, Response>
{
    public async ValueTask<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Email)) return Errors.EmptyEmail;
        if (string.IsNullOrWhiteSpace(command.Password)) return Errors.EmptyPassword;
        
        User? user = await userRepository.GetByEmailAsync(command.Email);
        if (user is null) return Errors.InvalidUserOrPassword;

        Result checkPassword = user.Password.CheckPassword(command.Password, hasher);

        if (checkPassword.IsFailure) return Result.Failure<Response>(checkPassword.Errors);

        RefreshToken? refreshToken = await refreshTokenRepository.GetByUserId(user.Id);

        if (refreshToken is null)
        {
            refreshToken = tokenService.GenerateRefreshToken(user);
            await refreshTokenRepository.AddAsync(refreshToken);
        }
        
        AccessToken accessToken = tokenService.GenerateAccessToken(user);
        
        var refTokenModel = new TokenModel(refreshToken.Token, accessToken.ExpiresAt);
        var accessTokenModel = new TokenModel(accessToken.Content, accessToken.ExpiresAt);
        var response = new Response(accessTokenModel, refTokenModel);
        return response;
    }
}