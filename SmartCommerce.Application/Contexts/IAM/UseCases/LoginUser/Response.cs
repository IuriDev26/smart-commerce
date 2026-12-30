using SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser.Models;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser;

public record Response(TokenModel AccessToken, TokenModel RefreshToken);