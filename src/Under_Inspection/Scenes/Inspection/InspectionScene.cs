using System;
using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Graphics;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;
using Under_Inspection.Models.Shifts;

namespace Under_Inspection.Scenes.Inspection;

public sealed class InspectionScene : Scene
{
    private readonly SceneResources _resources;
    private readonly PortraitRenderer _portrait;
    private readonly Shift _shift;
    private readonly UIStyle _style;
    private readonly FloatRect _screen;
    private readonly Screens _screens;

    private InspectionScreen _view;
    private bool _rulebookOpen;



    public InspectionScene(Shift shift, SceneResources resources, Screens screens)
    {
        _shift = shift;
        _style = resources.Style;
        _screen = resources.Screen;
        _screens = screens;
        _portrait = new PortraitRenderer(resources.Content);
        _resources = resources;
    }



    protected override void OnEnter()
    {
        _view = new InspectionScreen(_screen, _shift.InspectionDate, _shift.RulebookText, _shift.Level); if (_shift.Phase == ShiftPhase.Ready)
        {
            _shift.TryCallNext();
        }

        RefreshEntrant();
        RefreshClock();
    }

    protected override void OnMove(SceneFrame frame)
    {
        if (_shift.IsFinished || _rulebookOpen)
        {
            return;
        }

        _shift.Advance(frame.Time.DeltaSeconds);
        RefreshClock();
        if (_shift.IsFinished)
        {
            RefreshEntrant();
        }
    }

    protected override void OnCheckEnd(SceneFrame frame)
    {
        if (_shift.Result is ShiftResult result)
        {
            RequestTransition(SceneTransition.Replace(() => _screens.Summary(result)));
        }
    }

    protected override void OnInput(InputSnapshot input)
    {
        if (_rulebookOpen)
        {
            if (_view.RulebookRoot.Update(input) == _view.CloseRulebookButton)
            {
                _rulebookOpen = false;
                _view.RulebookRoot.CancelInteraction();
            }

            return;
        }


        UIButton? clicked = _view.Root.Update(input);
        if (clicked == _view.RulebookButton)
        {
            _rulebookOpen = true;
            _view.Root.CancelInteraction();
        }
        else if (clicked == _view.AllowButton)
        {
            _resources.PlayButtonClick();
            SubmitDecision(Decision.Allow);
        }
        else if (clicked == _view.DenyButton)
        {
            _resources.PlayButtonClick();
            SubmitDecision(Decision.Deny);
        }
        else if (clicked == _view.NextButton && _shift.TryCallNext())
        {
            _view.ResetDocumentSelection();
            _view.ClearDecision();
            RefreshEntrant();
        }
        else if (_view.TrySelectDocument(clicked))
        {
            RefreshEntrant();
        }
    }

    protected override void OnResetInput()
    {
        _view?.Root.CancelInteraction();
        _view?.RulebookRoot.CancelInteraction();
    }

    protected override void OnDrawUi(SpriteBatch batch)
    {
        _view.Root.Draw(batch, _style);

        DrawPortrait(batch, _view.PortraitFrame.Bounds, 192, 240);
        if (_view.DocumentPhotoFrame.IsVisible)
        {
            FloatRect photo = _view.DocumentPhotoFrame.Bounds;
            DrawPortrait(batch, photo, (int)photo.Width, (int)photo.Height);
        }

        if (_rulebookOpen)
        {
            _view.RulebookRoot.Draw(batch, _style);
        }
    }

    protected override void OnExit()
    {
        _portrait.Dispose();
    }

    private void DrawPortrait(SpriteBatch batch, FloatRect frame, int width, int height)
    {
        var destination = new Rectangle(
            (int)(frame.Left + (frame.Width - width) / 2f),
            (int)(frame.Top + (frame.Height - height) / 2f),
            width,
            height);
        _portrait.Draw(batch, destination);
    }

    private void RefreshClock()
    {
        int seconds = (int)MathF.Ceiling(_shift.RemainingSeconds);
        _view.ClockLabel.Text = $"Time {seconds / 60:00}:{seconds % 60:00}";
    }

    private void RefreshEntrant()
    {
        Entrant? entrant = _shift.CurrentEntrant;
        _portrait.SetAppearance(entrant?.Appearance);
        _view.EntrantCounter.Text = $"Entrant {_shift.CurrentNumber}";

        bool reviewing = _shift.Phase == ShiftPhase.Reviewing;
        _view.AllowButton.IsEnabled = reviewing;
        _view.DenyButton.IsEnabled = reviewing;
        _view.NextButton.IsEnabled = _shift.Phase == ShiftPhase.BetweenEntrants;
        _view.ShowEntrant(entrant, _shift.InspectionDate, _shift.EndedByClock);
    }

    private void SubmitDecision(Decision submitted)
    {
        Entrant? entrant = _shift.CurrentEntrant;
        if (entrant is null)
        {
            return;
        }

        if (_shift.TrySubmit(entrant.Id, submitted, out InspectionResult? result) && result is not null)
        {
            _view.ShowDecision(result);
            RefreshEntrant();
        }
    }
}
