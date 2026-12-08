using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Models.Endings;

public readonly record struct Threshold
{
    public Faction Faction { get; }
    public int Required { get; }
    public int StartLevel { get; }
    public int Deadline { get; }
    public CampaignEnding Ending { get; }



    public Threshold(Faction faction, int required, int deadline, CampaignEnding ending, int startLevel = 1)
    {
        Faction = faction;
        Required = required;
        StartLevel = startLevel;
        Deadline = deadline;
        Ending = ending;
    }



    public bool IncludesLevel(int level)
    {
        return level >= StartLevel && level <= Deadline;
    }
}