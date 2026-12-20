using SmartCommerce.Domain.SharedContext;

namespace SmartCommerce.Domain.IAM.Errors;

public abstract class EmailErrors
{
    public static Error EmptyEmailException => Error.Validation("O e-mail deve ser informado.");
    public static Error InvalidFormatEmailException => Error.Validation("Formato do e-mail inválido");
}