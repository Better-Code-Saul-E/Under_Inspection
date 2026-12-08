using System;

namespace Under_Inspection.Data;

public sealed class ShiftRecord
{
    public int Id { get; set; }
    public DateOnly InspectionDate { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public int DurationSeconds { get; set; }
}