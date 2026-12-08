using System;
using System.Collections.Generic;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Models.Inspection;

public class InspectionRules
{


    public DateOnly InspectionDate { get; }
    public int Level { get; }
    public string RulebookText { get; }



    public InspectionRules(DateOnly inspectionDate, int level = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);

        InspectionDate = inspectionDate;
        Level = level;
        RulebookText = BuildRulebook();
    }



    public InspectionVerdict Evaluate(Entrant entrant)
    {
        var violations = new List<Violation>();
        BoardingTicket ticket = entrant.Ticket;
        bool isAmerican = entrant.Nationality == DocumentProgression.American;

        if (ticket.PassengerName != entrant.FullName)
        {
            violations.Add(new Violation(
                "ticket.name", DocumentKind.BoardingTicket, DocumentField.Name,
                "The boarding ticket name differs from the name stated."));
        }

        if (isAmerican && !ticket.IsDomestic)
        {
            violations.Add(new Violation(
                "ticket.usDomestic", DocumentKind.BoardingTicket, DocumentField.WholeDocument,
                "U.S. nationals may travel within the U.S. only."));
        }

        var acceptedKinds = new HashSet<DocumentKind>();
        foreach (IdentityDocument document in entrant.Documents)
        {
            if (DocumentProgression.CanPresent(document.Kind, entrant.Nationality, ticket.IsDomestic, Level))
            {
                acceptedKinds.Add(document.Kind);
            }
            else
            {
                violations.Add(new Violation(
                    "document.eligibility", document.Kind, DocumentField.WholeDocument,
                    "This document requires an eligible level, nationality, and trip."));
            }

            CheckDocument(document, entrant, violations);
        }

        if (acceptedKinds.Contains(DocumentKind.CivicRegistryCard))
        {
            if (isAmerican && entrant.Documents.Count != 1)
            {
                violations.Add(new Violation(
                    "registry.onlyDocument", DocumentKind.CivicRegistryCard, DocumentField.WholeDocument,
                    "Present the Civic Registry Card as the sole document alongside the boarding ticket."));
            }
        }
        else if (isAmerican)
        {
            int required = DocumentProgression.RequiredUsDocumentCount(Level);
            if (acceptedKinds.Count < required)
            {
                violations.Add(new Violation(
                    "document.minimum", DocumentKind.BoardingTicket, DocumentField.WholeDocument,
                    $"U.S. nationals must present {required} eligible document(s) alongside the ticket."));
            }
        }
        else if (!acceptedKinds.Contains(DocumentKind.Passport))
        {
            violations.Add(new Violation(
                "passport.required", DocumentKind.Passport, DocumentField.WholeDocument,
                "A passport is required for this trip."));
        }

        return new InspectionVerdict(violations);
    }

    private void CheckDocument(IdentityDocument document, Entrant entrant, List<Violation> violations)
    {
        DocumentKind kind = document.Kind;
        if (document.NameOnDocument != entrant.FullName)
        {
            violations.Add(new Violation(
                "document.name", kind, DocumentField.Name,
                "The printed name differs from the name stated."));
        }

        if (kind == DocumentKind.SocialSecurity)
        {
            if (!HasDigits(document.SocialSecurity, 9))
            {
                violations.Add(new Violation(
                    "socialSecurity.digits", kind, DocumentField.SocialSecurityNumber,
                    "The Social Security number must contain exactly nine digits."));
            }

            return;
        }

        if (document.DateOfBirth != entrant.DateOfBirth)
        {
            violations.Add(new Violation(
                "document.birthDate", kind, DocumentField.DateOfBirth,
                "The printed birth date differs from the date stated."));
        }

        if (document.ExpiresOn < InspectionDate)
        {
            violations.Add(new Violation(
                "document.expiry", kind, DocumentField.ExpiresOn,
                "Document is expired."));
        }

        if (DocumentProgression.RequiresStar(kind, Level) && !document.HasRealIdStar)
        {
            violations.Add(new Violation(
                "document.star", kind, DocumentField.RealIdStar,
                "Required REAL ID star is missing."));
        }

        string? nationality = document.NationalityOnDocument;
        if (kind == DocumentKind.CivicRegistryCard && string.IsNullOrWhiteSpace(nationality))
        {
            violations.Add(new Violation(
                "document.nationalityMissing", kind, DocumentField.Nationality,
                "Nationality is missing from the Civic Registry Card."));
        }
        else if (!string.IsNullOrWhiteSpace(nationality) && nationality != entrant.Nationality)
        {
            violations.Add(new Violation(
                "document.nationality", kind, DocumentField.Nationality,
                "The printed nationality differs from the nationality stated."));
        }

        if (document.AgeOnDocument is int age && age != entrant.Age)
        {
            violations.Add(new Violation(
                "document.age", kind, DocumentField.Age,
                "The printed age differs from the age stated."));
        }

        if (kind == DocumentKind.CivicRegistryCard && !HasDigits(document.SocialCreditNumber, 7))
        {
            violations.Add(new Violation(
                "registry.socialCredit", kind, DocumentField.SocialCreditNumber,
                "The social credit number must contain exactly seven digits."));
        }
    }

    private static bool HasDigits(string? number, int length)
    {
        if (number is null || number.Length != length)
        {
            return false;
        }

        foreach (char character in number)
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return true;
    }

    private string BuildRulebook()
    {
        int required = DocumentProgression.RequiredUsDocumentCount(Level);
        var lines = new List<string>
        {
            "Check the boarding ticket and compare the passenger name.",
            "Match printed details with the statement and check expiry dates.",
            "U.S. nationals may board domestic flights only.",
            required == 1
                ? "A U.S. national needs one eligible document alongside the ticket."
                : "A U.S. national needs two different eligible documents alongside the ticket.",
            "Travelers of other nationalities use a passport and boarding ticket."
        };

        if (Level >= DocumentProgression.StateIdLevel)
        {
            lines.Add("State IDs are for U.S. nationals.");
        }

        if (Level >= DocumentProgression.StateIdStarLevel)
        {
            lines.Add("State IDs require the REAL ID star.");
        }

        if (Level >= DocumentProgression.DriversLicenseLevel)
        {
            lines.Add("Driver's licenses are for U.S. nationals.");
        }

        if (Level >= DocumentProgression.DriversLicenseStarLevel)
        {
            lines.Add("Driver's licenses require the REAL ID star.");
        }

        if (Level >= DocumentProgression.SocialSecurityLevel)
        {
            lines.Add("Social Security cards are for U.S. nationals. Check the name and nine digits.");
        }

        if (Level >= DocumentProgression.CivicRegistryLevel)
        {
            lines.Add("U.S., Russian, and North Korean nationals may use a Civic Registry Card on domestic flights.");
            lines.Add("The Civic Registry Card and boarding ticket fulfill the document requirement together.");
            lines.Add("The registry card must show a seven-digit social credit number.");
        }

        return string.Join("\n", lines);
    }
}
