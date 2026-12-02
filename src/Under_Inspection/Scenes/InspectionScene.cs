using System.Collections.Generic;
using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Graphics;
using Under_Inspection.Models;

namespace Under_Inspection.Scenes;

public sealed class InspectionScene : Scene
{
    private readonly PortraitRenderer _portrait;

    private readonly Shift _shift;
    private readonly UIStyle _style;
    private readonly FloatRect _screen;

    private UIRoot _root;
    private TextPanel _statementPanel;
    private TextPanel _documentPanel;
    private TextLabel _feedbackLabel;

    private Panel _documentCard;
    private Panel _documentTab;
    private TextLabel _documentTitle;

    private UIButton _allowButton;
    private UIButton _denyButton;



    public InspectionScene(Shift shift, UIStyle style, FloatRect screen, ContentManager content)
    {
        _shift = shift;
        _style = style;
        _screen = screen;

        _portrait = new PortraitRenderer(content);
    }



    protected override void OnEnter()
    {
        _root = new UIRoot(); 

        float left = _screen.Left + 40;
        float top = _screen.Top + 40f;
        float panelWidth = (_screen.Width - 120f) * 0.5f;
        float panelHeight = _screen.Height - 220f;
        float documentLeft = panelWidth + left + 40f;
        float feedBackY = panelHeight + top + 16f;
        float buttonY = feedBackY + 48f;

        _statementPanel = new TextPanel(new FloatRect(left, top, panelWidth, panelHeight), "");
        _documentPanel = new TextPanel(new FloatRect(documentLeft, top, panelWidth, panelHeight), "");
        _feedbackLabel = new TextLabel(new FloatRect(left, feedBackY, _screen.Width - 80f, 36f), "");
        _allowButton = new UIButton(new FloatRect(left, buttonY, 150f, 56f), "Allow");
        _denyButton = new UIButton(new FloatRect(left + 170f, buttonY, 150f, 56f), "Deny");
       
        _documentTitle = new TextLabel(new FloatRect(612, 96, 260, 60), "DOC TAB");
        _documentTitle.Tint = Palette.HudTextPrimary;

        IEnumerable<UIElement> documents = new List<UIElement>
        {
            _documentPanel
        };
        _documentCard = new Panel(new FloatRect(documentLeft, top, panelWidth, panelHeight), documents);
        _documentCard.FillColor = Palette.PassportPaper;

        _root.Add(_documentCard);
        
        _root.Add(_statementPanel);
        _root.Add(_feedbackLabel);
        _root.Add(_allowButton);
        _root.Add(_denyButton);

        RefreshEntrant();
    }

    private void RefreshEntrant()
    {
        Entrant? entrant = _shift.CurrentEntrant;
        _portrait.SetAppearance(entrant?.Appearance);


        if (entrant is null)
        {
            _statementPanel.Text = "Shift Complete";
            _documentPanel.Text = string.Empty;
            _allowButton.IsEnabled = false;
            _denyButton.IsEnabled = false;
            return;
        }


        IdentityDocument document = entrant.Document;

        string documentTitle = document.Kind switch
        {
            DocumentKind.DriversLicense => "Driver's License",
            DocumentKind.StateId => "State ID",
            DocumentKind.Passport => "Passport",
            DocumentKind.SocialSecurity => "Social Security",
            DocumentKind.CivicRegistryCard => "Civic Registry Card",
            _ => "Document"
        };

        var statement = new List<string>
        {
            "===Statement===",
            $"Inspection date: {_shift.InspectionDate:yyyy-MM-dd}",
            $"Name: {entrant.FullName}",
            $"Birth date: {entrant.DateOfBirth:yyyy-MM-dd}",
            $"Age: {entrant.Age}",
            $"Nationality: {entrant.Nationality}"
        };
        var documentLines = new List<string>
        {
            documentTitle,
            $"Name: {document.NameOnDocument}",
            $"Birth date: {document.DateOfBirth:yyyy-MM-dd}",
            $"Expiry: {document.ExpiresOn:yyyy-MM-dd}"
        };


        if (document.AgeOnDocument is int printedAge)
        {
            documentLines.Add($"Age: {printedAge}");
        }


        string? printedNationality = document.NationalityOnDocument;
        if (!string.IsNullOrWhiteSpace(printedNationality))
        {
            documentLines.Add($"Nationality: {printedNationality}");
        }
        else if (document.Kind == DocumentKind.CivicRegistryCard)
        {
            documentLines.Add("Nationality: Missing");
        }


        switch (document.Kind)
        {
            case DocumentKind.SocialSecurity:
                statement.Add($"Social Security number: {entrant.SocialSecurity}");

                string? printedSocialSecurity = document.SocialSecurity;
                string socialSecurityText = string.IsNullOrWhiteSpace(printedSocialSecurity)
                    ? "Missing"
                    : printedSocialSecurity;

                documentLines.Add($"Social Security number: {socialSecurityText}");
                break;

            case DocumentKind.CivicRegistryCard:
                statement.Add("Social credit number must contain exactly seven digits.");

                string? printedCreditNumber = document.SocialCreditNumber;
                string creditNumberText = string.IsNullOrWhiteSpace(printedCreditNumber)
                    ? "Missing"
                    : printedCreditNumber;

                documentLines.Add($"Social credit number: {creditNumberText}");
                break;

            case DocumentKind.DriversLicense:
            case DocumentKind.StateId:
                statement.Add("REAL ID star required.");

                string starText = document.HasRealIdStar ? "Present" : "Missing";

                documentLines.Add($"REAL ID star: {starText}");
                break;
        }

        _statementPanel.Text = string.Join("\n", statement);
        _documentPanel.Text = string.Join("\n", documentLines);
    }

    protected override void OnDraw(SpriteBatch batch)
    {
        const int width = 192;
        const int height = 240;
        const int padding = 16;

        var panel = _statementPanel.Bounds;
        var destination = new Rectangle(
            (int)panel.Right - width - padding,
            (int)panel.Bottom - height - padding,
            width,
            height);

        _portrait.Draw(batch, destination);
    }

    protected override void OnExit()
    {
        _portrait.Dispose();
    }

    protected override void OnDrawUi(SpriteBatch batch)
    {
        _root.Draw(batch, _style);
    }

    private void SubmitDecision(Decision submitted)
    {
        var entrant = _shift.CurrentEntrant;
        if (entrant is null)
        {
            return;
        }


        bool accepted = _shift.TrySubmit(entrant.Id, submitted, out InspectionResult? result);
        if (!accepted || result is null)
        {
            return;
        }


        _feedbackLabel.Text = result.Reason;
        RefreshEntrant();
    }

    protected override void OnInput(InputSnapshot input)
    {
        var clickedButton = _root.Update(input);

        if (clickedButton == _allowButton)
        {
            SubmitDecision(Decision.Allow);
        }
        else if (clickedButton == _denyButton)
        {
            SubmitDecision(Decision.Deny);
        }
    }
}