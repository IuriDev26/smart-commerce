namespace SmartCommerce.Application.Contexts.IAM.Models;

public record AccessToken(string Content, DateTimeOffset ExpiresAt);