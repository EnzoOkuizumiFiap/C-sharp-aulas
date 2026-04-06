using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recomenda.Domain.Entities;

namespace Recomenda.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração EF para a entidade User.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("PG_Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.Password)
            .HasMaxLength(500)
            .IsRequired();

        // BirthDate -> SetBirhDate (propriedade privada)
        builder.Property<DateOnly>("SetBirhDate")
            .HasColumnName("BirthDate")
            .HasConversion(
                v => v.ToDateTime(TimeOnly.MinValue),
                v => DateOnly.FromDateTime(v));

        // Salt (backing field da auto-property)
        builder.Property("Salt")
            .HasColumnName("Salt")
            .HasMaxLength(100)
            .IsRequired();

        //1..N
        builder.HasMany(u => u.Ratings)
            .WithOne()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        //1..1
        builder.HasOne(u => u.Configuration)
            .WithOne()
            .HasForeignKey<Recomenda.Domain.Entities.UserConfiguration>(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}