using Recomenda.Domain.Common;

namespace Recomenda.Domain.Entities;

//public - Acesso total
//private - Acesso restrito
//protected = Acesso restrito até classe pai
//internal - somente no Assembly

public class Movie : BaseEntity // Dois pontos extends e implements(Lembrete: I no começo da palavra);
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime LaunchDate { get; private set; }

    public Movie(string name, string description, DateTime launchDate)
    {
        Name = name;

        if (string.IsNullOrEmpty(description)) throw new Exception("Description is empty"); 
        Description = description;

        if (launchDate.Year < 1895) throw new Exception("Year must be greater than 1895");
        LaunchDate = launchDate;
        
        Active = false;
    }

    public string GetFullName()
    {
        return $"{Name} - {CreatedAt}";
    }
    
    public string GetFullName2 => $"{Name} - {CreatedAt}";


    public override string ToString()
    {
        return $"{Name} - {CreatedAt}";
    }
}