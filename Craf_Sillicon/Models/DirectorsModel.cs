namespace Craf_Sillicon.Models;

public class DirectorsModel
{
    public string? ClientName { get; set; }
    public string? Relation { get; set; }
    public string? SharePercentage { get; set; }

    public BehindTheSceneModel BehindTheScene { get; set; } = new();
}
