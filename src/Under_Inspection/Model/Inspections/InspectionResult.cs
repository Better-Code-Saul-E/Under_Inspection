using System;

namespace Under_Inspection.Models.Inspection;

public record InspectionResult
{
    public int EntrantId { get; }
    public Decision Submitted { get; }
    public InspectionVerdict Verdict { get; }
    public DateTime SubmittedAtUtc { get; }

    public Decision Expected => Verdict.Expected;
    public string Reason => Verdict.Summary;
    public bool IsCorrect => Submitted == Expected;




    public InspectionResult(int entrantId, Decision submitted, InspectionVerdict verdict)
    {
        EntrantId = entrantId;
        Submitted = submitted;
        Verdict = verdict;
        SubmittedAtUtc = DateTime.UtcNow;
    }
    
}
