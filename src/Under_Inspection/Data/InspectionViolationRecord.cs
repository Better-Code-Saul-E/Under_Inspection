using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Data;

public sealed class InspectionViolationRecord
{
    public int InspectionLogId { get; set; }
    public int DisplayOrder { get; set; }
    public string RuleId { get; set; } = string.Empty;
    public DocumentKind Kind { get; set; }
    public DocumentField Field { get; set; }
    public string Reason { get; set; } = string.Empty;
}