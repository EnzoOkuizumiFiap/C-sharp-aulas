using Recomenda.Domain.Entities;

namespace Recomenda.Application.DTOs;

public record MovieResponse(Guid id,string title)
{
    public MovieResponse FromDomain(Movie movie)
    {
        return new MovieResponse(movie.Id, title);
    }
};