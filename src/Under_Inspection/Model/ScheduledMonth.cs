using System;

namespace Under_Inspection.Models;

public readonly record struct ScheduledMonth
{
    public DateOnly InspectionDate { get; }
    public int RosterSeed { get; }



    public ScheduledMonth(DateOnly inspectionDate, int rosterSeed)
    {
        InspectionDate = inspectionDate;
        RosterSeed = rosterSeed;
    }
    
}