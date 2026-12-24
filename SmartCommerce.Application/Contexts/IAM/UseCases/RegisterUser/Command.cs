using SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;

public record Command(string Email, string Password, string Name) : IRequest<Response>;