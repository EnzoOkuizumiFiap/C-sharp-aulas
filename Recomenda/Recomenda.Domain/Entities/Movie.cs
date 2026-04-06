
namespace Recomenda.Domain.Entities;

//public - Acesso total
//private - Acesso restrito
//protected = Acesso restrito até classe pai
//internal - somente no Assembly
// Dois pontos extends e implements(Lembrete: I no começo da palavra);

public class Movie : Content
{
    public bool WinOscar { get; private set; }
    
    public bool WinGlobe { get; private set; }
    

    private Movie()
    {
    }

    public Movie(string name, string description, DateTime launchDate, bool winOscar, bool winGlobe,  List<Genre> genres)
        : base(name, description, launchDate, genres)
    {
        WinOscar = winOscar;
        WinGlobe = winGlobe;
    }
}