using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;

namespace Under_Inspection.Models.Endings;

public readonly record struct FactionTally(int Allowed, int Denied)
{
    public int Inspected => Allowed + Denied;

    internal FactionTally Record(Decision submitted)
    {
        return submitted == Decision.Allow
            ? this with { Allowed = Allowed + 1 }
            : this with { Denied = Denied + 1 };
    }
}

public readonly record struct FactionLedger(
    FactionTally UsLoyalists,
    FactionTally EuSpies,
    FactionTally ChineseSpies)
{
    public FactionTally GetTally(Faction faction)
    {
        return faction switch
        {
            Faction.UsLoyalist => UsLoyalists,
            Faction.EuSpy => EuSpies,
            Faction.ChineseSpy => ChineseSpies,
            _ => default
        };
    }

    public FactionLedger Record(Faction faction, Decision submitted)
    {
        return faction switch
        {
            Faction.UsLoyalist => this with { UsLoyalists = UsLoyalists.Record(submitted) },
            Faction.EuSpy => this with { EuSpies = EuSpies.Record(submitted) },
            Faction.ChineseSpy => this with { ChineseSpies = ChineseSpies.Record(submitted) },
            _ => this
        };
    }
}