namespace Recomenda.Domain.Entities;

public class Genre
{
    public string Name { get; private set; }
    
    public string Description { get; private set; }
    
    //N..N
    public List<Content> Contents { get; set; }

    public Genre(string name, string description)
    {
        Name = name;
        Description = description;
    }
}