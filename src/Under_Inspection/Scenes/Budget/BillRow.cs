using Core2D.UI;

namespace Under_Inspection.Scenes.Budget;

public readonly record struct BillRow
{
    public TextLabel Label { get; }
    public UIButton PayButton { get; }
    public UIButton ExtendButton { get; }



    public BillRow(TextLabel label, UIButton payButton, UIButton extendButton)
    {
        Label = label;
        PayButton = payButton;
        ExtendButton = extendButton;
    }
    
}