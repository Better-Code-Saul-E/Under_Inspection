using System.Collections.Generic;
using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Models;
using Under_Inspection.Models.Budget;

namespace Under_Inspection.Scenes.Budget;

public class BudgetScene : Scene
{
    private readonly GameSession _session;
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();
    private readonly List<BillRow> _rows = new List<BillRow>();

    private TextPanel _details;
    private UIButton _clostBudgetButton;



    public BudgetScene(GameSession session, SceneResources resources, Screens screens)
    {
        _session = session;
        _resources = resources;
        _screens = screens;
    }



    protected override void OnEnter()
    {
        _resources.StartLoadingSound();

        const int width = 1100;
        const int firstRowY = 164;
        const int rowHeight = 68;

        TextLabel title = new TextLabel(
            new FloatRect(32, 24, 1036, 48),
            $"Budget - Month {_session.MonthsCompleted + 1} of {GameSession.TotalMonths}",
            alignment: TextAlignment.Center);

        _details = new TextPanel(new FloatRect(32, 84, 1036, 72), string.Empty);
        List<UIElement> children = new List<UIElement>() { title, _details };

        for (int index = 0; index < _session.Bills.Count; index++)
        {
            int y = firstRowY + index * rowHeight;

            TextLabel label = new TextLabel(new FloatRect(32, y + 8, 630, 48), string.Empty);
            UIButton pay = new UIButton(new FloatRect(700, y, 160, 52), "Pay");
            UIButton extend = new UIButton(new FloatRect(880, y, 160, 52), "Extend");

            _rows.Add(new BillRow(label, pay, extend));
            children.Add(label);
            children.Add(pay);
            children.Add(extend);
        }

        int nextButtonY = firstRowY + _rows.Count * rowHeight + 16;
        int height = nextButtonY + 84;

        _clostBudgetButton = new UIButton(
            new FloatRect(400, nextButtonY, 300, 60), "Next Shift");
        children.Add(_clostBudgetButton);

        FloatRect screen = _resources.Screen;
        FloatRect bounds = new FloatRect(
            screen.Left + (screen.Width - width) / 2f,
            screen.Top + (screen.Height - height) / 2f,
            width,
            height);

        _root.Add(new Panel(bounds, children));
        RefreshBudget();
    }

    protected override void OnInput(InputSnapshot input)
    {
        UIButton? clicked = _root.Update(input);

        if (clicked is null)
        {
            return;
        }

        if (clicked == _clostBudgetButton)
        {
            RequestTransition(SceneTransition.Replace(_screens.CloseBudget));
            return;
        }

        for (int index = 0; index < _rows.Count; index++)
        {
            BillRow row = _rows[index];

            bool changed =
                (clicked == row.PayButton && _session.TryPayBill(index)) ||
                (clicked == row.ExtendButton && _session.TryExtendBill(index));

            if (changed)
            {
                RefreshBudget();
                return;
            }
        }
    }

    private void RefreshBudget()
    {
        _details.Text = $"Balance: {_session.Balance} credits\n" +
            $"Due from next paycheck: {_session.DeferredBillTotal} credits\n" +
            $"Months below zero: {_session.ConsecutiveNegativeMonths} of {GameSession.MaxNegativeMonths}";

        for (int index = 0; index < _rows.Count; index++)
        {
            BudgetBill bill = _session.Bills[index];
            BillRow row = _rows[index];

            row.Label.Text = $"{bill.Name} ({bill.Cost} credits) - {bill.Status}";
            row.PayButton.IsEnabled = _session.CanPayBill(index);
            row.ExtendButton.IsEnabled = _session.CanExtendBill(index);
        }

        _clostBudgetButton.IsEnabled = _session.CanCloseBudget;
    }

    protected override void OnDrawUi(SpriteBatch batch)
    {
        _root.Draw(batch, _resources.Style);
    }

    protected override void OnResetInput()
    {
        _root.CancelInteraction();
    }

    protected override void OnMove(SceneFrame frame)
    {
        _resources.UpdateLoadingSound();
    }

    protected override void OnExit()
    {
        _resources.StopLoadingSound();
    }
}