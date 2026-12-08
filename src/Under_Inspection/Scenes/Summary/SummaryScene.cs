using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Models.Shifts;

namespace Under_Inspection.Scenes.Summary;

public sealed class SummaryScene : Scene
{
    private readonly ShiftResult _result;
    private readonly int _balance;
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();

    private UIButton _budgetButton;
    private UIButton _backButton;



    public SummaryScene(ShiftResult result, int balance, SceneResources resources, Screens screens)
    {
        _result = result;
        _balance = balance;
        _resources = resources;
        _screens = screens;
    }



    protected override void OnEnter()
    {
        string heading = _result.EndedByClock ? "Time's Up" : "Shift Complete";

        string totals =
            $"Entrants processed: {_result.ProcessedCount}\n" +
            $"Correct decisions: {_result.CorrectCount}\n" +
            $"Incorrect decisions: {_result.IncorrectCount}\n" +
            $"Paycheck: {_result.PayCheck} credits\n" +
            $"Balance: {_balance} credits";

        TextLabel title = new TextLabel(new FloatRect(32, 24, 836, 48), heading);
        TextPanel body = new TextPanel(new FloatRect(32, 88, 836, 280), totals);

        _backButton = new UIButton(new FloatRect(120, 386, 300, 52), "Back to Title");
        _budgetButton = new UIButton(new FloatRect(480, 386, 300, 52), "Budget");

        FloatRect screen = _resources.Screen;
        FloatRect bounds = new FloatRect(
            screen.Left + (screen.Width - 900) / 2f, screen.Top + (screen.Height - 460) / 2f,
            900, 460);

        _root.Add(new Panel(
            bounds,
            new UIElement[] { title, body, _backButton, _budgetButton }));
    }

    protected override void OnInput(InputSnapshot input)
    {
        var clickedButton = _root.Update(input);

        if (clickedButton == _budgetButton)
        {
            RequestTransition(SceneTransition.Replace(_screens.Budget));
        }
        else if (clickedButton == _backButton)
        {
            RequestTransition(SceneTransition.Replace(_screens.Title));
        }
    }

    protected override void OnDrawUi(SpriteBatch batch)
    {
        _root.Draw(batch, _resources.Style);
    }

    protected override void OnResetInput()
    {
        _root.CancelInteraction();
    }
}