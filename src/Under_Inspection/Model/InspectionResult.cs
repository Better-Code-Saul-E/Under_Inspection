namespace Under_Inspection.Models;

public record InspectionResult
{
    public int EntrantId { get; }
    public Decision Submitted { get; }
    public Decision Expected { get; }
    public string Reason { get; }
    public bool IsCorrect => Submitted == Expected;



    public InspectionResult(int entrantId, Decision submitted,
        Decision expected, string reason)
    {
        EntrantId = entrantId;
        Submitted = submitted;
        Expected = expected;
        Reason = reason;
    }
}