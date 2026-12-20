namespace SmartCommerce.Domain.SharedContext.Entities;

public abstract class Entity
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset UpdateAt { get; protected set; }
}