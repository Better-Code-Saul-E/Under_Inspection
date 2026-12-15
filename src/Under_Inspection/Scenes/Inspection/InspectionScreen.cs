using System;
using System.Collections.Generic;
using Core2D.Core.Geometry;
using Core2D.UI;
using Microsoft.Xna.Framework;
using Under_Inspection.Graphics;
using Under_Inspection.Models.Endings;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;

namespace Under_Inspection.Scenes.Inspection;

internal sealed class InspectionScreen
{
    private static readonly string[] AllowLines =
    {
    "You may enter.",
    "Travel safely.",
    "Proceed to the gate.",
    "Everything checks out. Move along.",
    "You're clear. Next in line.",
    "Papers are good. Head to the gate.",
    "Approved. Keep the line moving.",
    "Your documents are in order. Go ahead.",
    "Cleared for transit. Next.",
    "All good. Step through."
    };

    private static readonly string[] DenyLines =
    {
    "Something doesn't add up here. Step out of line.",
    "I don't buy it. Entry denied.",
    "Nice try. Step aside.",
    "I don't trust these papers. Take it up with the records desk.",
    "You're not getting past this booth with that. Next.",
    "Save your excuses. Entry denied.",
    "I've seen better fakes than this. Out of line.",
    "Not on my shift. Step back.",
    "All hail ROSHKA. Entry denied.",
    "Glory to Mother Cho. You're not boarding today.",
    "ROSHKA doesn't tolerate sloppy paperwork. Step aside.",
    "For the glory of ROSHKA, clear the lane."
    };

    private readonly FloatRect _screen;
    private readonly int _level;
    private Panel _documentCard = null!;
    private DocumentKind _selectedDocument = DocumentKind.BoardingTicket;

    private readonly (DocumentKind Kind, UIButton Button)[] _tabs =
    {
        (DocumentKind.BoardingTicket, new UIButton(new FloatRect(0, 0, 200, 60), "Ticket")),
        (DocumentKind.Passport, new UIButton(new FloatRect(0, 0, 200, 60), "Passport")),
        (DocumentKind.StateId, new UIButton(new FloatRect(0, 0, 200, 60), "State ID")),
        (DocumentKind.DriversLicense, new UIButton(new FloatRect(0, 0, 200, 60), "License")),
        (DocumentKind.SocialSecurity, new UIButton(new FloatRect(0, 0, 200, 60), "Social Security")),
        (DocumentKind.CivicRegistryCard, new UIButton(new FloatRect(0, 0, 200, 60), "Civic Registry"))
    };

    public UIRoot Root { get; } = new();
    public UIRoot RulebookRoot { get; } = new();

    public TextLabel EntrantCounter { get; } = new(
        new FloatRect(700, 16, 520, 40), "Entrant 1", alignment: TextAlignment.Center);
    public TextLabel ClockLabel { get; } = new(
        new FloatRect(1248, 16, 300, 40), string.Empty, alignment: TextAlignment.Right);
    public UIButton RulebookButton { get; } = new(
        new FloatRect(1584, 6, 300, 60), "Rulebook", Palette.RulebookButton);
    public UIButton CloseRulebookButton { get; } = new(new FloatRect(360, 500, 280, 60), "Close");

    public Panel PortraitFrame { get; } = new(new FloatRect(0, 0, 540, 420), Array.Empty<UIElement>());
    private TextPanel StatementPanel { get; } = new(new FloatRect(0, 444, 540, 330), string.Empty);
    private TextPanel DocumentPanel { get; } = new(
        new FloatRect(36, 284, 780, 264), string.Empty, Palette.InkDark);
    private readonly TextPanel _documentNote = new(
        new FloatRect(64, 560, 746, 76), string.Empty, new Color(85, 66, 76))
    {
        IsVisible = false
    };
    private TextLabel FeedbackLabel { get; } = new(new FloatRect(24, 12, 1800, 42), string.Empty);

    public Panel DocumentPhotoFrame { get; } = new(
        new FloatRect(876, 284, 216, 270), Array.Empty<UIElement>(), Palette.HeaderFill)
    {
        IsVisible = false
    };

    private readonly TextLabel _documentTitle = new(
        new FloatRect(48, 40, 1044, 54), string.Empty, Palette.InkDark, alignment: TextAlignment.Center);
    private readonly TextLabel _numberCaption = new(
        new FloatRect(48, 150, 260, 44), string.Empty, Palette.InkDark);
    private readonly TextLabel _documentNumber = new(
        new FloatRect(340, 150, 752, 44), string.Empty, Palette.InkDark);
    private readonly TextLabel _dateCaption = new(
        new FloatRect(48, 216, 260, 44), string.Empty, Palette.InkDark);
    private readonly TextLabel _documentDate = new(
        new FloatRect(340, 216, 752, 44), string.Empty, Palette.InkDark);
    private readonly TextLabel _realIdStar = new(
        new FloatRect(1032, 40, 52, 52), "*", Palette.InkDark, alignment: TextAlignment.Center)
    {
        IsVisible = false
    };

    public UIButton DenyButton { get; } = new(new FloatRect(414, 3, 300, 72), "Deny", Palette.DenyDefault);
    public UIButton AllowButton { get; } = new(new FloatRect(774, 3, 300, 72), "Allow", Palette.AllowDefault);
    public UIButton NextButton { get; } = new(new FloatRect(1134, 3, 300, 72), "Next", Palette.NextButton);

    public InspectionScreen(FloatRect screen, DateOnly inspectionDate, string rulebookText, int level)
    {
        _screen = screen;
        _level = level;
        Root.Add(CreateHeader(inspectionDate));
        Root.Add(CreateLeftColumn());
        Root.Add(CreateRightColumn());
        Root.Add(CreateFeedbackStrip());
        Root.Add(CreateCommandBar());
        RulebookRoot.Add(CreateRulebook(rulebookText));
    }

    public bool TrySelectDocument(UIButton? clicked)
    {
        foreach (var (kind, button) in _tabs)
        {
            if (clicked == button && button.IsVisible && button.IsEnabled)
            {
                _selectedDocument = kind;
                return true;
            }
        }

        return false;
    }

    public void ResetDocumentSelection()
    {
        _selectedDocument = DocumentKind.BoardingTicket;
    }

    public void ShowEntrant(Entrant? entrant, DateOnly inspectionDate, bool endedByClock)
    {
        _documentNote.IsVisible = false;
        IdentityDocument? selected = FindDocument(entrant, _selectedDocument);
        if (selected is null)
        {
            ResetDocumentSelection();
        }

        UpdateTabs(entrant);
        _documentCard.IsVisible = entrant is not null;

        if (entrant is null)
        {
            StatementPanel.Text = endedByClock ? "Time's Up" : "Shift Complete";
            DocumentPanel.Text = string.Empty;
            DocumentPhotoFrame.IsVisible = false;
            _realIdStar.IsVisible = false;
            return;
        }

        StatementPanel.Text = string.Join("\n", new[]
        {
            "Statement",
            "\n",
            $"Inspection date: {inspectionDate:yyyy-MM-dd}",
            $"Name: {entrant.FullName}",
            $"Birth date: {entrant.DateOfBirth:yyyy-MM-dd}",
            $"Age: {entrant.Age}",
            $"Nationality: {entrant.Nationality}"
        });

        if (selected is null)
        {
            ShowTicket(entrant.Ticket);
        }
        else
        {
            ShowDocument(entrant, selected);
        }
    }

    public void ShowDecision(InspectionResult result)
    {
        string[] choices = result.Submitted == Decision.Allow ? AllowLines : DenyLines;
        string line = choices[Random.Shared.Next(choices.Length)];
        FeedbackLabel.Text = result.IsCorrect ? line : $"{line} Review flagged this decision.";
    }

    public void ClearDecision()
    {
        FeedbackLabel.Text = string.Empty;
    }

    private void UpdateTabs(Entrant? entrant)
    {
        int visibleIndex = 0;
        foreach (var (kind, button) in _tabs)
        {
            bool visible = entrant is not null &&
                (kind == DocumentKind.BoardingTicket || FindDocument(entrant, kind) is not null);
            button.IsVisible = visible;
            button.IsEnabled = visible && kind != _selectedDocument;

            if (visible)
            {
                button.LocalBounds = new FloatRect(visibleIndex * 208, 0, 200, 60);
                visibleIndex++;
            }
        }
    }

    private static IdentityDocument? FindDocument(Entrant? entrant, DocumentKind kind)
    {
        if (entrant is null)
        {
            return null;
        }

        foreach (IdentityDocument document in entrant.Documents)
        {
            if (document.Kind == kind)
            {
                return document;
            }
        }

        return null;
    }

    private void ShowTicket(BoardingTicket ticket)
    {
        _documentCard.FillColor = Palette.PassportPaper;
        _documentTitle.Text = "Boarding Ticket";
        _numberCaption.Text = "Flight number";
        _documentNumber.Text = ticket.FlightNumber;
        _dateCaption.Text = "Flight date";
        _documentDate.Text = ticket.FlightDate.ToString("yyyy-MM-dd");
        _dateCaption.IsVisible = true;
        _documentDate.IsVisible = true;
        DocumentPhotoFrame.IsVisible = false;
        _realIdStar.IsVisible = false;

        DocumentPanel.Text = string.Join("\n", new[]
        {
            $"Passenger: {ticket.PassengerName}",
            $"From: {ticket.Origin}, USA",
            $"To: {ticket.Destination}",
            $"Destination country: {ticket.DestinationCountry}"
        });
    }

    private void ShowDocument(Entrant entrant, IdentityDocument document)
    {
        _documentCard.FillColor = document.Kind switch
        {
            DocumentKind.DriversLicense => Palette.LicensePaper,
            DocumentKind.StateId => Palette.StateIdPaper,
            DocumentKind.SocialSecurity => Palette.SsnPaper,
            DocumentKind.CivicRegistryCard => Palette.RegistryPaper,
            _ => Palette.PassportPaper
        };
        _documentTitle.Text = document.Kind switch
        {
            DocumentKind.DriversLicense => "Driver's License",
            DocumentKind.StateId => "State ID",
            DocumentKind.Passport => "Passport",
            DocumentKind.SocialSecurity => "Social Security Card",
            DocumentKind.CivicRegistryCard => "Civic Registry Card",
            _ => "Document"
        };

        bool socialSecurity = document.Kind == DocumentKind.SocialSecurity;
        bool showsStar = document.Kind is DocumentKind.StateId or DocumentKind.DriversLicense;
        _realIdStar.IsVisible = showsStar && document.HasRealIdStar;
        DocumentPhotoFrame.IsVisible = document.Kind is
            DocumentKind.Passport or DocumentKind.StateId or
            DocumentKind.DriversLicense or DocumentKind.CivicRegistryCard;
        _numberCaption.Text = socialSecurity ? "SSN" : "ID number";
        _documentNumber.Text = socialSecurity ? document.SocialSecurity ?? "Missing" : document.Number;
        _dateCaption.Text = "Expiry";
        _documentDate.Text = document.ExpiresOn.ToString("yyyy-MM-dd");
        _dateCaption.IsVisible = !socialSecurity;
        _documentDate.IsVisible = !socialSecurity;

        var lines = new List<string> { $"Name: {document.NameOnDocument}" };
        if (!socialSecurity)
        {
            lines.Add($"Birth date: {document.DateOfBirth:yyyy-MM-dd}");
        }

        if (document.Kind == DocumentKind.Passport)
        {
            lines.Add($"Issuing country: {document.IssuingCountry}");
            lines.Add($"Nationality: {document.NationalityOnDocument ?? "Missing"}");
        }

        if (document.Kind == DocumentKind.CivicRegistryCard)
        {
            lines.Add($"Nationality: {document.NationalityOnDocument ?? "Missing"}");
            lines.Add($"Age: {document.AgeOnDocument?.ToString() ?? "Missing"}");
            lines.Add($"Social credit number: {document.SocialCreditNumber ?? "Missing"}");
        }

        DocumentPanel.Text = string.Join("\n", lines);
        string? note = FactionSignals.NoteFor(entrant, document.Kind, _level);
        _documentNote.Text = note ?? string.Empty;
        _documentNote.IsVisible = note is not null;
    }

    private Panel CreateHeader(DateOnly inspectionDate)
    {
        TextLabel monthLabel = new(new FloatRect(36, 16, 520, 40), inspectionDate.ToString("MMMM yyyy"));
        return new Panel(
            new FloatRect(_screen.Left, _screen.Top, _screen.Width, 72),
            new UIElement[] { monthLabel, EntrantCounter, ClockLabel, RulebookButton },
            Palette.HeaderFill);
    }

    private Panel CreateLeftColumn()
    {
        return new Panel(
            new FloatRect(_screen.Left + 36, _screen.Top + 96, 540, 774),
            new UIElement[] { PortraitFrame, StatementPanel },
            Color.Transparent);
    }

    private Panel CreateRightColumn()
    {
        var tabButtons = new List<UIElement>(_tabs.Length);
        foreach (var (_, button) in _tabs)
        {
            tabButtons.Add(button);
        }

        Panel tabBar = new(new FloatRect(0, 0, 1272, 66), tabButtons, Color.Transparent);
        _documentCard = new Panel(
            new FloatRect(66, 18, 1140, 660),
            new UIElement[]
            {
                _documentTitle, _realIdStar, _numberCaption, _documentNumber,
                _dateCaption, _documentDate, DocumentPanel, DocumentPhotoFrame, _documentNote
            },
            Palette.PassportPaper);

        Panel documentViewer = new(
            new FloatRect(0, 78, 1272, 696), new UIElement[] { _documentCard }, Color.Transparent);
        return new Panel(
            new FloatRect(_screen.Left + 612, _screen.Top + 96, 1272, 774),
            new UIElement[] { tabBar, documentViewer },
            Color.Transparent);
    }

    private Panel CreateFeedbackStrip()
    {
        return new Panel(
            new FloatRect(_screen.Left + 36, _screen.Top + 888, 1848, 66),
            new UIElement[] { FeedbackLabel });
    }

    private Panel CreateCommandBar()
    {
        return new Panel(
            new FloatRect(_screen.Left + 36, _screen.Top + 966, 1848, 78),
            new UIElement[] { DenyButton, AllowButton, NextButton });
    }

    private Panel CreateRulebook(string rulebookText)
    {
        const int width = 1000;
        const int height = 600;

        TextLabel title = new(
            new FloatRect(32, 24, 936, 48), "Rulebook", alignment: TextAlignment.Center);
        TextPanel rules = new(new FloatRect(32, 90, 936, 390), rulebookText);
        Panel card = new(
            new FloatRect((_screen.Width - width) / 2f, (_screen.Height - height) / 2f, width, height),
            new UIElement[] { title, rules, CloseRulebookButton });

        return new Panel(_screen, new UIElement[] { card }, new Color(0, 0, 0, 160));
    }
}