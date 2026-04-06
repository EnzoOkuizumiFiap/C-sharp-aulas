using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recomenda.Domain.Entities;

namespace Recomenda.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração EF para a entidade UserConfiguration.
/// </summary>
public class UserConfigurationConfiguration : IEntityTypeConfiguration<Recomenda.Domain.Entities.UserConfiguration>
{
    public void Configure(EntityTypeBuilder<Recomenda.Domain.Entities.UserConfiguration> builder)
    {
        builder.ToTable("PG_UserConfigurations");

        builder.HasKey(uc => uc.Id);

        builder.Property(uc => uc.UserId)
            .IsRequired();

        builder.HasIndex(uc => uc.UserId)
            .IsUnique();

        builder.Property(uc => uc.Theme)
            .HasMaxLength(50)
            .HasDefaultValue("Dark");

        builder.Property(uc => uc.EnableNotifications)
            .HasDefaultValue(false);
    }
}