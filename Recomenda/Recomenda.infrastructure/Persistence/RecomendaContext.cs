using Microsoft.EntityFrameworkCore;
using Recomenda.Domain.Entities;
using Recomenda.Infrastructure.Persistence.Configurations;
using UserConfiguration = Recomenda.Domain.Entities.UserConfiguration;

namespace Recomenda.Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core do projeto Recommenda.
/// Configura o mapeamento das entidades para qualquer banco de dados.
/// </summary>
public class RecomendaContext(DbContextOptions<RecomendaContext> options) : DbContext(options)
{
    //CODE FIRST
    
    public DbSet<Content> Contents { get; set; }
    
    public DbSet<Movie> Movies { get; set; }
    
    public DbSet<Serie> Series { get; set; }
    
    public DbSet<Genre> Genres { get; set; }
    
    public DbSet<Rating> Ratings { get; set; }

    public DbSet<User> Users { get; set; }
    
    public DbSet<UserConfiguration> UserConfigurations { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecomendaContext).Assembly);
    }
}