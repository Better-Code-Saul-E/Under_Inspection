using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Models.Inspection;

public sealed record Violation
{
    public string RuleId { get; }
    public DocumentKind Kind { get; }
    public DocumentField Field { get; }
    public string Reason { get; }



    public Violation(string ruleId, DocumentKind kind, DocumentField field, string reason)
    {
        RuleId = ruleId;
        Kind = kind;
        Field = field;
        Reason = reason;
    }

}