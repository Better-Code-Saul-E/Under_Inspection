using System;

namespace Under_Inspection.Models.Entrants;

public class IdentityDocument
{
    public DocumentKind Kind { get; }
    public string Number { get; }
    public string NameOnDocument { get; }
    public string IssuingCountry { get; }
    public string? SocialSecurity { get; }
    public string? SocialCreditNumber { get; }
    public string? NationalityOnDocument { get; }
    public int? AgeOnDocument { get; }
    public bool HasRealIdStar { get; }
    public DateOnly ExpiresOn { get; }
    public DateOnly DateOfBirth { get; }



    public IdentityDocument(DocumentKind kind, string number, string nameOnDocument,
        string issuingCountry, bool hasRealIdStar, DateOnly expiresOn,
        string? socialSecurity, string? nationalityOnDocument, DateOnly dateOfBirth,
        string? socialCreditNumber, int? ageOnDocument)
    {
        Kind = kind;
        Number = number;
        NameOnDocument = nameOnDocument;
        IssuingCountry = issuingCountry;
        ExpiresOn = expiresOn;
        HasRealIdStar = hasRealIdStar;
        SocialSecurity = socialSecurity;
        NationalityOnDocument = nationalityOnDocument;
        DateOfBirth = dateOfBirth;
        SocialCreditNumber = socialCreditNumber;
        AgeOnDocument = ageOnDocument;
    }


    
}

