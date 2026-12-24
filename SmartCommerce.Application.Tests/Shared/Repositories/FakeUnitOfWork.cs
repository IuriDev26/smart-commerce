using SmartCommerce.Application.Contexts.Shared.Repositories;

namespace SmartCommerce.Application.Tests.Shared.Repositories;

public class FakeUnitOfWork : IUnitOfWork
{
    public bool WasCommitted { get; private set; }
    public bool WasRollbacked { get; private set; }
    
    public Task CommitAsync()
    {
        WasCommitted = true;
        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        WasRollbacked = true;
        return Task.CompletedTask;
    }
}