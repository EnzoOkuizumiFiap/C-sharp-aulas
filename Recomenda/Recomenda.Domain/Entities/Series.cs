using Recomenda.Domain.Enums;

namespace Recomenda.Domain.Entities;

public class Series : Content
{
    public int SeasonCount { get; private set; }
    
    public int EpisodeCount { get; private set; }
    
    public Series(string name, string description, DateTime launchDate, int episodeCount, int seasonCount) : base(name, description, launchDate)
    {
        Validate(seasonCount, episodeCount);
        EpisodeCount = episodeCount;
        SeasonCount = seasonCount;
    }

    private static void Validate(int seasonCount, int episodeCount)
    {
        if (seasonCount < 1 || episodeCount < 1) throw new Exception("Invalid season/episode count.");
    }
}