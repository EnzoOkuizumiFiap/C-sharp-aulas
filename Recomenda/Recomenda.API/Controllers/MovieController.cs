using Microsoft.AspNetCore.Mvc;
using Recomenda.Application.DTOs;
using Recomenda.Application.Services;

namespace Recomenda.API.Controllers
{
    // api/movie
    // url/api/movie
    // http://localhost:5063/api/movie
    
    //Controller para requisições HTTP
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly MovieService _movieService;
        //GET, POST, DELETE, PUT

        public MovieController(MovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpPost]
        public IActionResult Create(MovieRequest request)
        {
            try
            {
                var movie = _movieService.Create(request);
                return Ok(movie);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
