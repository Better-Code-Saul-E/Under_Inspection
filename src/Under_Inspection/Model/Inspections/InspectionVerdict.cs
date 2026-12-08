using System.Collections.Generic;

namespace Under_Inspection.Models.Inspection;

public class InspectionVerdict
{
    public IReadOnlyList<Violation> Violations { get; }
    public Decision Expected => Violations.Count == 0 ? Decision.Allow : Decision.Deny;
    public string Summary => Violations.Count switch
    {
        0 => "Document passed inspection.",
        1 => Violations[0].Reason,
        _ => $"{Violations[0].Reason} (+{Violations.Count - 1} more)"
    };



    public InspectionVerdict(List<Violation> violations)
    {
        Violations = violations;
    }
    
}