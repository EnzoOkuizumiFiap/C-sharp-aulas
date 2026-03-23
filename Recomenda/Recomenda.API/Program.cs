using Microsoft.EntityFrameworkCore;
using Recomenda.Application.Services;
using Recomenda.infrastructure.Persistence;

namespace Recomenda.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddDbContext<RecomendaContext>(options =>
        {
            options.UseOracle(builder.Configuration.GetConnectionString("RecomendaOracle"));
            //options.UseMySql(builder.Configuration.GetConnectionString("RecomendaMYSQL"));
        });

        builder.Services.AddScoped<IMovieService, MovieService>();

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