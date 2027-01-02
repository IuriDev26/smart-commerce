using System.ComponentModel.DataAnnotations;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Options;

public sealed record IamDatabaseOptions()
{
    public const string SectionName = "Database:IAM";
    
    [Required(ErrorMessage = $"{SectionName}:ConnectionString")]
    public required string ConnectionString { get; init; }
}