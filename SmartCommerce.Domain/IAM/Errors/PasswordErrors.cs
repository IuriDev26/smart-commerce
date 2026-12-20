using SmartCommerce.Domain.SharedContext;

namespace SmartCommerce.Domain.IAM.Errors;

public class PasswordErrors
{
    public static Error EmptyPassword => Error.Validation("A senha não pode ser vazia.");

    public static Error InvalidFormat =>
        Error.Validation(
            "A senha deve conter pelo menos 8 caracteres, um caractere especial, uma letra maiúscula e uma minúscula");
    
    public static Error InvalidHash => Error.InternalError("O hash da senha e inválido.");
    public static Error InvalidPassword => Error.InternalError("Usuário e/ou senha invalidos.");
}