using System;

namespace Under_Inspection.Models;

public class InspectionRules
{
    public DateOnly InspectionDate { get; }



    public InspectionRules(DateOnly inspectionDate)
    {
        InspectionDate = inspectionDate;
    }



    public (Decision Expected, string Reason) Evaluate(Entrant entrant)
    {
        IdentityDocument document = entrant.Document;

        if (document.NameOnDocument != entrant.FullName)
        {
            return (Decision.Deny, "The printed name differs from the name stated.");
        }
        if (document.DateOfBirth != entrant.DateOfBirth)
        {
            return (Decision.Deny, "The printed birth date differs from the date stated.");
        }
        if (document.AgeOnDocument is int printedAge && printedAge != entrant.Age)
        {
            return (Decision.Deny, "The printed age differs from the age stated.");
        }


        string? docNationality = document.NationalityOnDocument;
        bool hasDocNationality = !string.IsNullOrWhiteSpace(docNationality);

        if (hasDocNationality && docNationality != entrant.Nationality)
        {
            return (Decision.Deny, "The printed nationality differs from the nationality stated.");
        }
        if (document.ExpiresOn < InspectionDate)
        {
            return (Decision.Deny, "Document is expired.");
        }


        bool requiresStar = document.Kind == DocumentKind.DriversLicense || document.Kind == DocumentKind.StateId;

        if (requiresStar && !document.HasRealIdStar)
        {
            return (Decision.Deny, "Required REAL ID star is missing.");
        }
        if (document.Kind == DocumentKind.SocialSecurity && string.IsNullOrWhiteSpace(document.SocialSecurity))
        {
            return (Decision.Deny, "The Social Security is missing.");
        }
        else if (document.Kind == DocumentKind.SocialSecurity && document.SocialSecurity != entrant.SocialSecurity)
        {
            return (Decision.Deny, "The Social Security differs from what is stated stated.");
        }


        if (document.Kind == DocumentKind.CivicRegistryCard)
        {
            if (!hasDocNationality)
            {
                return (Decision.Deny, "Nationality is missing from the registry card.");
            }


            string? socialCreditNumber = document.SocialCreditNumber;

            if (socialCreditNumber is null || socialCreditNumber.Length != 7)
            {
                return (Decision.Deny, "The social credit number must be seven digits long.");
            }

            foreach (char character in socialCreditNumber)
            {
                if (character < '0' || character > '9')
                {
                    return (Decision.Deny, "The social credit number must use digits 0-9.");
                }
            }
        }


        return (Decision.Allow, "Document passed inspection.");
    }
}