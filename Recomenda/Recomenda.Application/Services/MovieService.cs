using Recomenda.Application.DTOs;
using Recomenda.Domain.Entities;

namespace Recomenda.Application.Services;

// Contém as interfaces e implementações da lógica de aplicação (casos de uso)
public class MovieService
{
    //A Lista _movies foi tipada como Movie (está em Domain/Entities/Movies.cs)
    private List<Movie> _movies = [];

    //CRUD - Create / MovieRequest faz a validação dos dados
    public MovieResponse Create(MovieRequest request)
    {
        // Se Title do Movie existe ele manda um Exception, caso não, adiciona a Movie na lista _movies.
        if(Exists(request.titleM)) throw new Exception("Movie title already exists");
        // Converte DTO (MovieRequest) em uma Entidade (Movie) para ser compatível com o tipo da lista _movies.
        _movies.Add(request.ToDomain());

        // Retorna Id e Title do Movie
        return new MovieResponse(Guid.NewGuid(), request.titleM);
    }

    public bool Exists(string title)
    {
        // x -> percorre a lista de _movies (por meio do Count)
        // x.Name == title -> Em seguida compara com o title que foi passado na requisição 
        return _movies.Count(x => x.Name == title) > 0;
    }
}