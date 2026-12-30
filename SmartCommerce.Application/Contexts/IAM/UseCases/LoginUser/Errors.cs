using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser;

public abstract class Errors
{
    public static Error EmptyEmail => Error.Validation("O E-mail não pode ser vazio.");
    public static Error EmptyPassword => Error.Validation("A Senha não pode ser vazia.");
    public static Error InvalidUserOrPassword => Error.Validation("Usuário e/ou senha invalidos.");
    
}