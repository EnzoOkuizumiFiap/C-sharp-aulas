using Recomenda.Domain.Common;

namespace Recomenda.Domain.Entities;

//Genres
public class Genre: BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    
    public string Description { get; private set; } = string.Empty;


    //N..N
    public List<Content> Contents { get; set; } = [];

    private Genre()
    {
    }

    public Genre(string name,string description)
    {
        Name = name;
        Description = description;
    }
}