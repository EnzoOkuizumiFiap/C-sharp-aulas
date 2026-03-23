using Recomenda.Application.DTOs;
using Recomenda.Domain.Entities;

namespace Recomenda.Application.Services;

/// <summary>
/// Implementação dos serviços de negócio para o domínio de filmes.
/// Responsável por criar, listar, buscar e remover filmes.
/// </summary>
public class MovieService : IMovieService
{
    //A Lista _movies foi tipada como Movie (está em Domain/Entities/Movies.cs)
    private readonly List<Movie> _movies = [];
    
    /// <inheritdoc />
    public IReadOnlyList<MovieResponse> GetAll()
    {
        //select m.* from movies m
        return _movies.Select(MovieResponse.FromDomain).ToList();
    }
    
    /// <inheritdoc />
    public MovieResponse? GetById(Guid id)
    {
        //select m.* from movie m where m.id = _id
        var movie = _movies.Find(m => m.Id == id);
        
        return movie is null ? null : MovieResponse.FromDomain(movie);
    }

    /// <inheritdoc />
    //CRUD - Create / MovieRequest faz a validação dos dados
    public MovieResponse Create(MovieRequest request)
    {
        // Se Title do Movie existe ele manda um Exception, caso não, adiciona a Movie na lista _movies.
        if (ExistsByTitle(request.titleM)) throw new InvalidOperationException("Já existe um filme com este título");
        
        // Converte DTO (MovieRequest) em uma Entidade (Movie) para ser compatível com o tipo da lista _movies.
        var movie = request.ToDomain();
        
        // Insert into movies ()
        _movies.Add(movie);

        // Retorna Id e Title do Movie
        return MovieResponse.FromDomain(movie);
    }

    /// <inheritdoc />
    public bool ExistsByTitle(string title)
    {
        //select m.* from movies m where uppercase(m.title) = uppercase(_title)
        return _movies.Exists(m => m.Name.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    /// <inheritdoc />
    public bool ExistsById(Guid id)
    {
        //select * from movies where id == _id
        return _movies.Exists(m => m.Id == id);
    }

    /// <inheritdoc />
    public bool Delete(Guid id)
    {
        //DELETE FROM MOVIES where id = _id
        return _movies.RemoveAll(m => m.Id == id) > 0;
    }
}