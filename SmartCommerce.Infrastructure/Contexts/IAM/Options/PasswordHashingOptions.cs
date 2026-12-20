using System.ComponentModel.DataAnnotations;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Options;

public class PasswordHashingOptions
{
    [Required(ErrorMessage = "PasswordHashing:SaltSize")]
    public short SaltSize { get; init; }
    
    [Required(ErrorMessage = "PasswordHashing:KeySize")]
    public short KeySize { get; init; }
    
    [Required(ErrorMessage = "PasswordHashing:Iterations")]
    public int Iterations { get; init; }
    
    [Required(ErrorMessage = "PasswordHashing:SplitChar")]
    public char SplitChar { get; init; }

    [Required(ErrorMessage = "PasswordHashing:PasswordPepper")]
    public required string PasswordPepper { get; init; }
}