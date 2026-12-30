using SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.LoginUser;

public record Command(string Email, string Password) : IRequest<Response>;