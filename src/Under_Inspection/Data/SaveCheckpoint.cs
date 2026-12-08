using System;
using Under_Inspection.Models.Endings;

namespace Under_Inspection.Models;

public sealed record SaveCheckpoint(
    DateOnly FirstInspectionDate,
    int EntrantCount,
    float DurationSeconds,
    int Seed,
    int MonthsCompleted,
    int Balance,
    int DeferredBillTotal,
    int ConsecutiveNegativeMonths)
{
    public FactionLedger Ledger { get; init; }
    public CampaignEnding? Ending { get; init; }

    public bool CanResume => Ending is null &&
                             MonthsCompleted >= 0 &&
                             MonthsCompleted < GameSession.TotalMonths &&
                             ConsecutiveNegativeMonths < GameSession.MaxNegativeMonths;
}
