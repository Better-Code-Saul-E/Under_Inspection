namespace Under_Inspection.Models.Budget;

public sealed record BudgetBill
{
    public string Name { get; }
    public int Cost { get; }
    public BillStatus Status { get; set; }



    public BudgetBill(string name, int cost, BillStatus status = BillStatus.Due)
    {
        Name = name;
        Cost = cost;
        Status = status;
    }
}