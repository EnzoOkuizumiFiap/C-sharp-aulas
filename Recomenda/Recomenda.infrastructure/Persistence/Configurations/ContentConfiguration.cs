using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recomenda.Domain.Entities;

namespace Recomenda.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração EF para a hierarquia Content (Movie, Serie)
/// </summary>
public class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> builder)
    {
        builder.ToTable("PG_Contents");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(c => c.LaunchDate)
            .IsRequired();

        builder.HasDiscriminator<string>("Type")
            .HasValue<Movie>("Movie")
            .HasValue<Serie>("Serie");

        builder.Property("Type")
            .HasMaxLength(20);

        // N:N com Genre
        builder.HasMany(c => c.Genres)
            .WithMany(g => g.Contents)
            .UsingEntity(j => j.ToTable("ContentGenres"));

        // 1:N Ratings
        builder.HasMany(c => c.Ratings)
            .WithOne()
            .HasForeignKey(r => r.ContentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
