using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Graphics;
using Under_Inspection.Models;

namespace Under_Inspection.Scenes.News;

public sealed class NewspaperScene : Scene
{
    private readonly GameSession _session;
    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly NewspaperPage[] _pages;
    private readonly UIRoot _root = new UIRoot();
    private readonly TextLabel _headline;
    private readonly TextPanel _body;
    private readonly TextLabel _pageNumber;
    private readonly UIButton _previous;
    private readonly UIButton _next;
    private readonly UIButton _start;

    private int _pageIndex;



    public NewspaperScene(GameSession session, SceneResources resources, Screens screens)
    {
        _session = session;
        _resources = resources;
        _screens = screens;

        int level = session.MonthsCompleted + 1;
        _pages = NewspaperIssues.ForLevel(level);

        FloatRect screen = resources.Screen;
        float width = screen.Width - 144;
        float height = screen.Height - 144;
        var masthead = new TextLabel(
            new FloatRect(36, 24, width - 72, 54),
            "The Terminal Bulletin", Palette.InkDark, alignment: TextAlignment.Center);
        var date = new TextLabel(
            new FloatRect(36, 84, width - 72, 40),
            $"Level {level}  |  {session.CurrentShift.InspectionDate:MMMM d, yyyy}",
            Palette.InkDark, alignment: TextAlignment.Center);

        _headline = new TextLabel(
            new FloatRect(60, 164, width - 120, 56), string.Empty, Palette.InkDark);
        _body = new TextPanel(
            new FloatRect(48, 232, width - 96, height - 368), string.Empty, Palette.InkDark);

        float controlsTop = height - 100;
        _previous = new UIButton(new FloatRect(48, controlsTop, 84, 56), "<");
        _pageNumber = new TextLabel(
            new FloatRect(140, controlsTop + 4, 120, 48),
            string.Empty, Palette.InkDark, alignment: TextAlignment.Center);
        _next = new UIButton(new FloatRect(268, controlsTop, 84, 56), ">");
        _start = new UIButton(
            new FloatRect(width - 408, controlsTop, 360, 56), "Start the shift", Palette.NextButton);

        _root.Add(new Panel(
            new FloatRect(screen.Left + 72, screen.Top + 72, width, height),
            new UIElement[] { masthead, date, _headline, _body, _previous, _pageNumber, _next, _start },
            Palette.PassportPaper));
    }



    protected override void OnEnter()
    {
        _resources.StartLoadingSound();

        RefreshPage();
    }

    protected override void OnInput(InputSnapshot input)
    {
        UIButton? clicked = _root.Update(input);
        if (clicked == _previous && _pageIndex > 0)
        {
            _pageIndex--;
            RefreshPage();
        }
        else if (clicked == _next && _pageIndex + 1 < _pages.Length)
        {
            _pageIndex++;
            RefreshPage();
        }
        else if (clicked == _start)
        {
            RequestTransition(SceneTransition.Replace(() => _screens.Briefing(_session.CurrentShift)));
        }
    }

    protected override void OnResetInput()
    {
        _root.CancelInteraction();
    }

    protected override void OnDrawUi(SpriteBatch batch)
    {
        _root.Draw(batch, _resources.Style);
    }

    private void RefreshPage()
    {
        NewspaperPage page = _pages[_pageIndex];
        _headline.Text = page.Headline;
        _body.Text = page.Body;
        _pageNumber.Text = $"{_pageIndex + 1} / {_pages.Length}";
        _previous.IsEnabled = _pageIndex > 0;
        _next.IsEnabled = _pageIndex + 1 < _pages.Length;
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