using System;
using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Graphics;
using Under_Inspection.Models;
using Under_Inspection.Models.Endings;

namespace Under_Inspection.Scenes.Ending;

public sealed class EndingScene : Scene
{

    private readonly SceneResources _resources;
    private readonly Screens _screens;
    private readonly UIRoot _root = new UIRoot();
    private readonly Page[] _pages;
    private readonly TextLabel _heading;
    private readonly TextPanel _body;
    private readonly TextLabel _pageNumber;
    private readonly UIButton _previous;
    private readonly UIButton _next;
    private readonly UIButton _title;
    private int _pageIndex;



    public EndingScene(GameSession session, SceneResources resources, Screens screens)
    {
        _resources = resources;
        _screens = screens;

        CampaignEnding ending = session.Ending
            ?? throw new InvalidOperationException("Resolve the campaign ending before opening this scene.");
        Story story = GetStory(ending);
        _pages = new[]
        {
            new Page(story.Outcome, story.FirstPage),
            new Page("After the Shift", story.SecondPage),
            new Page("Campaign Results", ShowResults(session))
        };

        FloatRect screen = resources.Screen;
        float width = screen.Width - 144;
        float height = screen.Height - 144;
        float controlsTop = height - 100;
        var headline = new TextLabel(
            new FloatRect(36, 34, width - 72, 56), story.Title,
            Palette.InkDark, alignment: TextAlignment.Center);

        _heading = new TextLabel(
            new FloatRect(60, 140, width - 120, 48), string.Empty, Palette.InkDark);
        _body = new TextPanel(
            new FloatRect(48, 204, width - 96, height - 340), string.Empty, Palette.InkDark);
        _pageNumber = new TextLabel(
            new FloatRect(140, controlsTop + 4, 120, 48), string.Empty,
            Palette.InkDark, alignment: TextAlignment.Center);
        _previous = new UIButton(new FloatRect(48, controlsTop, 84, 56), "<");
        _next = new UIButton(new FloatRect(268, controlsTop, 84, 56), ">");
        _title = new UIButton(
            new FloatRect(width - 408, controlsTop, 360, 56), "Return to Title", Palette.NextButton);

        _root.Add(new Panel(
            new FloatRect(screen.Left + 72, screen.Top + 72, width, height),
            new UIElement[] { headline, _heading, _body, _previous, _pageNumber, _next, _title },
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
        else if (clicked == _title)
        {
            RequestTransition(SceneTransition.Replace(_screens.Title));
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
        Page page = _pages[_pageIndex];
        _heading.Text = page.Heading;
        _body.Text = page.Body;
        _pageNumber.Text = $"{_pageIndex + 1} / {_pages.Length}";
        _previous.IsEnabled = _pageIndex > 0;
        _next.IsEnabled = _pageIndex + 1 < _pages.Length;
        _title.IsVisible = !_next.IsEnabled;
        _title.IsEnabled = _title.IsVisible;
    }

    private static Story GetStory(CampaignEnding ending)
    {
        return ending switch
        {
            CampaignEnding.StarsAndStripes => new Story(
            "Stars and Stripes",
            "What Remains",
            "Every Loyalist you quietly waved past Booth 4 carried orders, frequencies, and names between cut-off cities. " +
            "By midnight on the final day, those scattered cells moved at once—cutting rail switches, jamming Ministry " +
            "repeaters, and storming transit hubs from coast to coast before ROSHKA garrisons could organize a response.\n\n" +
            "At O'Hare, the loudspeakers cut out mid-broadcast, replaced by gunfire and static in the concourse. " +
            "By dawn, Premier Cho was in custody and the occupation command structure had collapsed from the inside out.",
            "The old flag went back up over Terminal 4 at sunrise, and the barricades came down. The fighters who took " +
            "the concourse cheered in the streets, firing into the air and tearing down Ministry posters.\n\n" +
            "Everyone else stood quietly in the cold. The life you were promised would return was already gone—burned away " +
            "by years of occupation, rationing, and war. You are free, and your son is free, but as the liberators " +
            "celebrated, the liberated only mourned."),

            CampaignEnding.AtlanticDawn => new Story(
            "Atlantic Dawn",
            "The Ideal Ending",
            "The transit manifests and courier dispatches slipped through your gate gave the European Union the exact " +
            "intelligence it needed. Coalition forces breached the Atlantic blockade, dismantled ROSHKA's occupation " +
            "corridors, and pushed inland toward Chicago without burning the cities down to save them.\n\n" +
            "Unlike the others, the European command didn't come to annex or collect debts. Relief convoys rolled into " +
            "the Midwest before the smoke even cleared—bringing food, medicine, engineers, and rebuilding aid for everyone, " +
            "regardless of where they came from.",
            "The order to unseal the international gates came down at sunrise. You stood beside your son as the locks " +
            "were cut, the borders reopened, and the departures board flickered back to life for the first time since 2034.\n\n" +
            "Clinics opened in the housing blocks, clean water returned to the taps, and families finally reunited across " +
            "the concourse. For the first time in years, tomorrow didn't look like a sentence."),

            CampaignEnding.NewManagement => new Story(
            "New Management",
            "Replacement",
            "With your quiet cooperation, Chinese observers mapped every rail line, power grid, and population registry " +
            "in the Midwest. Once ROSHKA's occupation collapsed, Beijing moved in immediately—and turned the territory " +
            "into a permanent demographic project.\n\n" +
            "Within months, the new administration rolled out mandatory medical screenings across every housing sector. " +
            "Under the guise of public health and population management, non-Asian men and women were systematically " +
            "rounded up and forcibly sterilized to erase the existing population within a generation.",
            "Your badge still unlocks Booth 4 at O'Hare, though the lines look different every month as new settlers " +
            "arrive from across the Pacific to fill the emptying housing blocks.\n\n" +
            "The heating works, the water is clean, and the terminal runs on time—built over a country being quietly " +
            "bred out of existence."),

            CampaignEnding.NextInLine => new Story(
            "Next in Line",
            "Erased",
            "You kept your head down, followed every rule, and stamped the papers for twenty-five straight months. " +
            "You never missed a quota, never helped a rebel, and never gave the Ministry a reason to question your loyalty.\n\n" +
            "It didn't save you. Once your usefulness ran out and your file was closed, black-van teams came through " +
            "your apartment door in the middle of the night. You and your family were taken quietly without a single shot fired.",
            "By sunrise, the blood had been scrubbed from the stairwell and a newly assigned family was already carrying " +
            "boxes through your front door.\n\n" +
            "Your neighbors kept their eyes on the floor and pretended they didn't recognize the furniture being hauled " +
            "to the incinerator. Within a week, nobody spoke your name. It was as if none of you had ever existed."),

            CampaignEnding.BudgetFailure => new Story(
             "Account Closed",
             "Insolvent",
             "Three consecutive months in the red triggered an automatic Directorate audit. Your housing stipend was revoked, " +
             "your apartment locks keyed out, and your transit clearance voided before your shift even ended.\n\n" +
             "Stripped of credits and ration cards in the middle of a Chicago winter, you gave whatever scraps you could " +
             "find to your son until your body finally gave out from starvation in the unheated concrete.",
             "Left alone in the cold with no ration card, no shelter, and nowhere left to turn, your son couldn't bear " +
             "what was waiting for him. Before the Ministry cleanup crew cleared the unit at the end of the week, " +
             "he took his own life.\n\n" +
             "By Monday morning, the apartment had been swept out, and another inspector was already sitting in Booth 4."),

            _ => throw new ArgumentOutOfRangeException(nameof(ending))
        };
    }

    private static string ShowResults(GameSession session)
    {
        FactionLedger ledger = session.Ledger;
        return string.Join("\n", new[]
        {
            $"Levels finished: {session.MonthsCompleted}",
            $"Closing balance: {session.Balance} credits",
            string.Empty,
            $"U.S. Loyalists: {ledger.UsLoyalists.Allowed} allowed, {ledger.UsLoyalists.Denied} denied",
            $"EU spies: {ledger.EuSpies.Allowed} allowed, {ledger.EuSpies.Denied} denied",
            $"Chinese spies: {ledger.ChineseSpies.Allowed} allowed, {ledger.ChineseSpies.Denied} denied"
        });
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