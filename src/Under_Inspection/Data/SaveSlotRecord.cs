using System;

namespace Under_Inspection.Data;

public sealed class SaveSlotRecord
{
    public int Id { get; set; }
    public int Version { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; }

    public int Seed { get; set; }
    public DateOnly FirstInspectionDate { get; set; }
    public int EntrantCount { get; set; }
    public float DurationSeconds { get; set; }

    public int MonthsCompleted { get; set; }
    public int Balance { get; set; }
    public int DeferredBillTotal { get; set; }
    public int ConsecutiveNegativeMonths { get; set; }
}