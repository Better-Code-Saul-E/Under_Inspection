using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;

namespace Under_Inspection.Scenes.Title;

public sealed class TitleScene : Scene
{
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();

    private TextLabel _title;
    private UIButton _newGameButton;
    private UIButton _continueButton;
    private bool _confirmingReplacement;



    public TitleScene(SceneResources resources, Screens screens)
    {
        _resources = resources;
        _screens = screens;
    }



    protected override void OnEnter()
    {
        _resources.StartLoadingSound();

        _title = new TextLabel(
            new FloatRect(36, 30, 528, 52),
            "Under Inspection",
            alignment: TextAlignment.Center);

        _newGameButton = new UIButton(new FloatRect(120, 110, 360, 64), "New Game");
        _continueButton = new UIButton(new FloatRect(120, 194, 360, 64), "Continue")
        {
            IsEnabled = _screens.HasContinueSave()
        };

        FloatRect screen = _resources.Screen;
        FloatRect bounds = new FloatRect(
            screen.Left + (screen.Width - 600) / 2f,
            screen.Top + (screen.Height - 300) / 2f,
            600,
            300);

        _root.Add(new Panel(
            bounds, new UIElement[] { _title, _newGameButton, _continueButton }));
    }

    protected override void OnInput(InputSnapshot input)
    {
        var clicked = _root.Update(input);

        if (clicked == _newGameButton)
        {
            if (_continueButton.IsEnabled && !_confirmingReplacement)
            {
                _resources.PlayButtonClick();
                SetConfirmation(true);
                return;
            }

            RequestTransition(SceneTransition.Replace(_screens.NewGame));
        }
        else if (clicked == _continueButton)
        {
            if (_confirmingReplacement)
            {
                _resources.PlayButtonClick();
                SetConfirmation(false);
                return;
            }

            RequestTransition(SceneTransition.Replace(_screens.ContinueGame));
        }
    }

    private void SetConfirmation(bool confirming)
    {
        _confirmingReplacement = confirming;
        _title.Text = confirming ? "Replace your saved campaign?" : "Under Inspection";
        _newGameButton.Text = confirming ? "Replace Save" : "New Game";
        _continueButton.Text = confirming ? "Cancel" : "Continue";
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