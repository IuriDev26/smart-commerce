using Mediator;
using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;

public interface IRequest<TResponse> : ICommand<Result<TResponse>>
{
    
}