using Recomenda.Application.DTOs;
using Recomenda.Application.Services;
using Recomenda.Infrastructure.Persistence;
namespace Recomenda.Infrastructure;

/// <summary>
/// Repositório para operações de persistência e consulta de filmes.
/// </summary>
public sealed class MovieRepository(RecomendaContext recomendaContext) : IMovieRepository
{
    /// <inheritdoc />
    public IReadOnlyList<MovieResponse> GetAll()
    {
        return recomendaContext.Movies
            .OrderBy(m => m.Name)
            .Select(MovieResponse.FromDomain)
            .ToList();
    }

    /// <inheritdoc />
    public MovieResponse? GetById(Guid id)
    {
        var movie = recomendaContext.Movies
            .FirstOrDefault(m => m.Id == id);

        return movie is null ? null : MovieResponse.FromDomain(movie);
    }

    /// <inheritdoc />
    public MovieResponse Create(MovieRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.titleM))
            throw new InvalidOperationException("O título do filme é obrigatório");

        if (ExistsByTitle(request.titleM))
            throw new InvalidOperationException("Já existe um filme com este título");

        var movie = request.ToDomain();

        recomendaContext.Movies.Add(movie);
        recomendaContext.SaveChanges();

        return MovieResponse.FromDomain(movie);
    }

    /// <inheritdoc />
    public bool ExistsByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return false;

        var normalizedTitle = title.Trim().ToLower();

        return recomendaContext.Movies
            .Any(m => m.Name.ToLower() == normalizedTitle);
    }

    /// <inheritdoc />
    public bool ExistsById(Guid id)
    {
        return recomendaContext.Movies
            .Any(m => m.Id == id);
    }

    /// <inheritdoc />
    public bool Delete(Guid id)
    {
        var movie = recomendaContext.Movies.FirstOrDefault(m => m.Id == id);
        if (movie is null)
            return false;

        recomendaContext.Movies.Remove(movie);
        recomendaContext.SaveChanges();

        return true;
    }
}