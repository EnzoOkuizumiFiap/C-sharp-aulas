using Microsoft.AspNetCore.Mvc;
// using Recomenda.Domain;
// using Recomenda.Domain.Entities;

namespace Recomenda.API.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
    
    // public void CreateMovie()
    // {
    //     Movie newMovie = new 
    //         Movie("Agente Noturno", "Agente Nortuno 2", new DateTime(2021, 12, 20));
    //
    //     //concatenou string
    //     string movie = newMovie.Name + " - " + newMovie.CreatedAt; //"Agente Noturno - 20/10/2021";
    //     
    //     //interpolar string
    //     string movie2 = $"{newMovie.Name} - {newMovie.CreatedAt}"; //"Agente Noturno - 20/10/2021";
    //
    //     string movie3 = newMovie.GetFullName();
    //
    //     string movie4 = newMovie.GetFullName2;
    //
    //
    //     string movie6 = newMovie.ToString(); // Recomenda.Domain.Entities.Movie
    // }
}

