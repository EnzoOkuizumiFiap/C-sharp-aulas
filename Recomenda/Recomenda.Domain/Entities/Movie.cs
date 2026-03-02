using Recomenda.Domain.Common;
using Recomenda.Domain.Enums;

namespace Recomenda.Domain.Entities;

//public - Acesso total
//private - Acesso restrito
//protected = Acesso restrito até classe pai
//internal - somente no Assembly

public class Movie : Content // Dois pontos extends e implements(Lembrete: I no começo da palavra);
{
    public bool WinOscar { get; private set; }
    
    public Movie(string name, string description, DateTime launchDate, bool winOscar, ContentTypeEnum contentTypeEnum) : base(name, description, launchDate, contentTypeEnum)
    {
        WinOscar = winOscar;
    }
}