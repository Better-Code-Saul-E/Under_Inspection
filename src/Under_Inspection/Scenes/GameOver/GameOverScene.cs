using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Models;

namespace Under_Inspection.Scenes.GameOver;

public sealed class GameOverScene : Scene
{
    private readonly GameSession _session;
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();

    private UIButton _backButton;



    public GameOverScene(GameSession session, SceneResources resources, Screens screens)
    {
        _session = session;
        _resources = resources;
        _screens = screens;
    }



    protected override void OnEnter()
    {
        _resources.StartLoadingSound();

        TextLabel title = new TextLabel(
            new FloatRect(32, 24, 836, 48), "Game Over",
            alignment: TextAlignment.Center);

        TextPanel details = new TextPanel(
            new FloatRect(32, 92, 836, 160),
            $"Your balance stayed below zero for {_session.ConsecutiveNegativeMonths} consecutive months.\n" +
            $"Final balance: {_session.Balance} credits");

        _backButton = new UIButton(new FloatRect(300, 270, 300, 56), "Back to Title");

        FloatRect screen = _resources.Screen;
        FloatRect bounds = new FloatRect(
            screen.Left + (screen.Width - 900) / 2f,
            screen.Top + (screen.Height - 360) / 2f,
            900,
            360);

        _root.Add(new Panel(bounds, new UIElement[] { title, details, _backButton }));
    }

    protected override void OnInput(InputSnapshot input)
    {
        if (_root.Update(input) == _backButton)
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

    protected override void OnMove(SceneFrame frame)
    {
        _resources.UpdateLoadingSound();
    }

    protected override void OnExit()
    {
        _resources.StopLoadingSound();
    }
}