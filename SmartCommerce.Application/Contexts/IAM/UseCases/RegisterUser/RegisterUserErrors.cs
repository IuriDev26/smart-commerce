using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;

public abstract class RegisterUserErrors
{
    public static Error EmailAlreadyRegistered => Error.BusinessRuleViolation("E-mail já cadastrado.");
}