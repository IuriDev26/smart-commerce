using SmartCommerce.Domain.SharedContext;

namespace SmartCommerce.Domain.IAM.Errors;

public class UserErrors
{
    public static Error InvalidName() => Error.Validation("Nome de Usuário não pode ser vazio");
}