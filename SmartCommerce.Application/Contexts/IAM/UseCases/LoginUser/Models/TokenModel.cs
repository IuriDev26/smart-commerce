namespace SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser.Models;

public record TokenModel(string Content, DateTimeOffset ExpiresAt);