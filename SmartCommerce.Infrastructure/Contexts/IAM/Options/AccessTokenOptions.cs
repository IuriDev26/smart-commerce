using System.ComponentModel.DataAnnotations;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Options;

public class AccessTokenOptions
{
    [Required(ErrorMessage = "AccessToken:ExpiresInSeconds")]
    public int ExpiresInSeconds { get; init; }
    
    [Required(ErrorMessage = "AccessToken:PrivateKey")]
    public string PrivateKey { get; init; } = string.Empty;
}