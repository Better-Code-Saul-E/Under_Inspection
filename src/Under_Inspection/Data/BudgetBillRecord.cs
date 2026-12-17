using Under_Inspection.Models.Budget;

namespace Under_Inspection.Data;

public sealed class BudgetBillRecord
{
    public int ShiftId { get; set; }
    public int DisplayOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Cost { get; set; }
    public BillStatus Status { get; set; }
}