using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Models.Endings;

public static class EndingResolver
{
    public const int UsStartLevel = 8;
    public const int UsDeadline = 15;
    public const int EuStartLevel = 6;
    public const int EuDeadline = 20;
    public const int ChineseStartLevel = 10;
    public const int ChineseDeadline = 22;

    // The order determines which ending wins if two thresholds are met on the same shift.
    private static readonly Threshold[] Thresholds =
    {
        new Threshold(Faction.UsLoyalist, 15, UsDeadline, CampaignEnding.StarsAndStripes, startLevel: UsStartLevel),
        new Threshold(Faction.EuSpy, 25, EuDeadline, CampaignEnding.AtlanticDawn, startLevel: EuStartLevel),
        new Threshold(Faction.ChineseSpy, 15, ChineseDeadline, CampaignEnding.NewManagement, startLevel: ChineseStartLevel)
    };

    internal static bool IsFactionActive(Faction faction, int level)
    {
        foreach (Threshold threshold in Thresholds)
        {
            if (threshold.Faction == faction)
            {
                return threshold.IncludesLevel(level);
            }
        }

        return false;
    }

    public static CampaignEnding? ResolveAfterShift(FactionLedger ledger, int level)
    {
        foreach (Threshold threshold in Thresholds)
        {
            if (threshold.IncludesLevel(level) &&
                ledger.GetTally(threshold.Faction).Allowed >= threshold.Required)
            {
                return threshold.Ending;
            }
        }

        return level == GameSession.TotalMonths ? CampaignEnding.NextInLine : null;
    }
}