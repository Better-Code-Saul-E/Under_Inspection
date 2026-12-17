using System;
using System.Collections.Generic;
using Under_Inspection.Models.Endings;

namespace Under_Inspection.Data;

public sealed class ShiftRecord
{
    public int Id { get; set; }
    public int? CampaignSeed { get; set; }
    public DateTime? CampaignStartedAtUtc { get; set; }
    public int Level { get; set; }
    public DateOnly InspectionDate { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public float DurationSeconds { get; set; }
    public float ElapsedSeconds { get; set; }
    public bool EndedByClock { get; set; }

    public int EntrantCount { get; set; }
    public int ProcessedCount { get; set; }
    public int CorrectCount { get; set; }
    public int PayCheck { get; set; }
    public int? BalanceAfter { get; set; }
    public int? DeferredBillTotalAfter { get; set; }
    public CampaignEnding? Ending { get; set; }

    public List<EntrantRecord> Entrants { get; } = new();
    public List<BudgetBillRecord> Bills { get; } = new();
}
