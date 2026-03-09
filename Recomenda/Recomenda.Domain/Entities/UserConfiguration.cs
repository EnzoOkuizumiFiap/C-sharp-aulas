namespace Recomenda.Domain.Entities;

public class UserConfiguration
{
    public string Theme { get; private set; } = "Dark";

    public bool EnableNotifications { get; private set; }
    
    //1..1
    public Guid UserId { get; private set; }

    public UserConfiguration(Guid userId)
    {
        UserId = userId;
    }
}