using Microsoft.EntityFrameworkCore;
using Recomenda.Domain.Entities;

namespace Recomenda.infrastructure.Persistence;

public class RecomendaContext : DbContext
{
    public RecomendaContext(DbContextOptions<RecomendaContext> options) : base(options)
    {
        
    }
    
    public DbSet<Movie> Movies { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Genre> Genres { get; set; }
}