using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.Shared.Entities;

namespace SmartCommerce.Infrastructure.Contexts.IAM;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(Entity).IsAssignableFrom(entityType.ClrType)) continue;
            
            modelBuilder
                .Entity(entityType.ClrType)
                .HasKey(nameof(Entity.Id))
                .HasName($"{entityType.ClrType.Name.ToLowerInvariant()}_pkey");
                
            modelBuilder
                .Entity(entityType.ClrType)
                .Property(nameof(Entity.Id))
                .HasColumnName("id")
                .IsRequired();
                
            modelBuilder
                .Entity(entityType.ClrType)
                .Property(nameof(Entity.CreatedAt))
                .HasColumnName("created_at")
                .HasColumnType("timestamptz")
                .IsRequired();
                
            modelBuilder
                .Entity(entityType.ClrType)
                .Property(nameof(Entity.UpdatedAt))
                .HasColumnName("updated_at")
                .HasColumnType("timestamptz")
                .IsRequired();
            
            
        }
        
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        IEnumerable<EntityEntry<Entity>> entries = ChangeTracker
            .Entries<Entity>()
            .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified);

        foreach (EntityEntry<Entity> entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(x => x.CreatedAt).CurrentValue = DateTimeOffset.Now;
                    break;
                case EntityState.Modified:
                    entry.Property(x => x.UpdatedAt).CurrentValue = DateTimeOffset.Now;
                    break;
                default:
                    break;
            }
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}