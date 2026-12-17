using System;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Data;

public sealed class DocumentRecord
{
    public int Id { get; set; }
    public int EntrantId { get; set; }
    public EntrantRecord? Entrant { get; set; }
    public int DisplayOrder { get; set; }
    public DocumentKind Kind { get; set; }

    public string? Number { get; set; }
    public string? NameOnDocument { get; set; }
    public string? IssuingCountry { get; set; }

    public DateOnly? ExpiresOn { get; set; }
    public DateOnly? DateOfBirth { get; set; }

    public bool HasRealIdStar { get; set; }

    public string? SocialSecurity { get; set; }
    public string? SocialCreditNumber { get; set; }
    public string? NationalityOnDocument { get; set; }
    public int? AgeOnDocument { get; set; }
    public string? SpyNote { get; set; }
}