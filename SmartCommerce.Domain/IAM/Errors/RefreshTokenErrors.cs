using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Domain.IAM.Errors;

public abstract class RefreshTokenErrors
{
    public static Error InvalidId => Error.Validation("Falha criar Id do Refresh Token");
    public static Error InvalidExpiration => Error.Validation("Falha definir expiração do Refresh Token");
}