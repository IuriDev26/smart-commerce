using SmartCommerce.Domain.Shared;

namespace SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;

public interface IHandler<in TRequest, TResponse> : Mediator.ICommandHandler<TRequest, Result<TResponse>>
    where TRequest : IRequest<TResponse>;