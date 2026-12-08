using System;

namespace Under_Inspection.Models.Entrants;

public sealed record TravelPermit
{

    public string IdentityDocumentNumber { get; }
    public DateOnly ExpiresOn { get; }



    public TravelPermit(string identityDocumentNumber, DateOnly expiresOn)
    {
        IdentityDocumentNumber = identityDocumentNumber;
        ExpiresOn = expiresOn;
    }
}