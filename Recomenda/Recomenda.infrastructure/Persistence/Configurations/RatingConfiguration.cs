using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recomenda.Domain.Entities;

namespace Recomenda.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração EF para a entidade Rating.
/// </summary>
public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("PG_Ratings");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ContentId)
            .IsRequired();

        builder.Property(r => r.UserId)
            .IsRequired();

        builder.Property(r => r.Score)
            .IsRequired();

        builder.HasIndex(r => new { r.ContentId, r.UserId })
            .IsUnique();
    }
}