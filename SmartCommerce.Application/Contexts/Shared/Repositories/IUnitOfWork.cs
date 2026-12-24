namespace SmartCommerce.Application.Contexts.Shared.Repositories;

public interface IUnitOfWork
{
    Task CommitAsync();
    Task RollbackAsync();
}