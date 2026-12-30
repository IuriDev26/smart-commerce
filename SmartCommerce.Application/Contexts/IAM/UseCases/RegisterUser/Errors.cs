using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;

public abstract class Errors
{
    public static Error EmailAlreadyRegistered => Error.BusinessRuleViolation("E-mail já cadastrado.");
}