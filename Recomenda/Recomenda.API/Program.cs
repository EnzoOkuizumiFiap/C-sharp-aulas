using Microsoft.EntityFrameworkCore;
using Recomenda.Application.Services;
using Recomenda.Infrastructure;
using Recomenda.Infrastructure.Persistence;

namespace Recomenda.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddDbContext<RecomendaContext>(options =>
        {
            // Conexão com o MySQL
            //var connectionString = builder.Configuration.GetConnectionString("RecommendaMySQL");
            //options.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString));
            
            // Conexão com o Oracle
            options.UseOracle(builder.Configuration.GetConnectionString("RecommendaOracle"));
        });

        builder.Services.AddScoped<IMovieRepository, MovieRepository>();

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}