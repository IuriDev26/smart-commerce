using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.IAM.Enums;
using SmartCommerce.Infrastructure.Contexts.IAM.Converters;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Mappings;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnType("nvarchar(400)")
            .IsRequired();

        builder.OwnsOne(x => x.Email, e =>
        {
            e.Property(x => x.Address)
                .HasColumnName("email")
                .HasColumnType("nvarchar(400)")
                .IsRequired();
        });

        builder.OwnsOne(x => x.Password, e =>
        {
            e.Property(x => x.Hash)
                .HasColumnName("password_hash")
                .HasColumnType("nvarchar(32)");
        });

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(20)")
            .HasConversion<SnakeCaseEnumConverter<UserStatus>>();
    }
}