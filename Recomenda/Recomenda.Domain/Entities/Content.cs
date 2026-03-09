using System.Net.Mime;
using Recomenda.Domain.Common;
using Recomenda.Domain.Entities;
using Recomenda.Domain.Enums;

namespace Recomenda.Domain.Entities;

public class Content : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime LaunchDate { get; private set; }
    
    public List<Genre> Genres { get; private set; }

    //public ContentTypeEnum? ContentType { get; private set; } //? - pode ser nulo

    public Content(string name, string description, DateTime launchDate,  List<Genre> genres)
    {
        Name = name;

        if (string.IsNullOrEmpty(description)) throw new Exception("Description is empty"); 
        Description = description;

        if (launchDate.Year < 1895) throw new Exception("Year must be greater than 1895");
        LaunchDate = launchDate;
        
        Active = false;

        Genres = genres;
    }
}