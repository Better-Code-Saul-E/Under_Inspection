using System;
using System.Collections.Generic;
using Under_Inspection.Models.Inspection;

namespace Under_Inspection.Data;

public sealed class InspectionLog
{
    public int Id { get; set; }
    public int EntrantId { get; set; }
    public EntrantRecord? Entrant { get; set; }

    public Decision Submitted { get; set; }
    public Decision Expected { get; set; }

    public string? Reason { get; set; }
    public DateTime SubmittedAt { get; set; }

    public List<InspectionViolationRecord> Violations { get; } = new();
}