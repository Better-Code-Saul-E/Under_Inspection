using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Models.Shifts;

namespace Under_Inspection.Scenes.Briefing;

public sealed class BriefingScene : Scene
{
    private readonly Shift _shift;
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();

    private UIButton _beginButton;



    public BriefingScene(Shift shift, SceneResources resources, Screens screens)
    {
        _shift = shift;
        _resources = resources;
        _screens = screens;
    }



    protected override void OnEnter()
    {
        _resources.StartLoadingSound();

        string instructions =
            $"Inspection date: {_shift.InspectionDate:yyyy-MM-dd}\n" +
            $"Entrants: {_shift.EntrantCount}\n" +
            _shift.RulebookText;

        TextLabel title = new TextLabel(new FloatRect(36, 24, 1008, 50), "Shift Briefing");
        TextPanel body = new TextPanel(new FloatRect(36, 90, 1008, 430), instructions);
        _beginButton = new UIButton(new FloatRect(360, 550, 360, 64), "Begin Shift");

        FloatRect screen = _resources.Screen;
        FloatRect cardBounds = new FloatRect(
            screen.Left + (screen.Width - 1080) / 2f,
            screen.Top + (screen.Height - 650) / 2f,
            1080,
            650);

        _root.Add(new Panel(cardBounds, new UIElement[] { title, body, _beginButton }));
    }

    protected override void OnInput(InputSnapshot input)
    {
        if (_root.Update(input) == _beginButton)
        {
            RequestTransition(SceneTransition.Replace(() => _screens.Inspection(_shift)));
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

    protected override void OnMove(SceneFrame frame)
    {
        _resources.UpdateLoadingSound();
    }

    protected override void OnExit()
    {
        _resources.StopLoadingSound();
    }
}