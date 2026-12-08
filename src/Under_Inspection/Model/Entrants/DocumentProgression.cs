namespace Under_Inspection.Models.Entrants;

public static class DocumentProgression
{
    public const string UnitedStates = "USA";
    public const string American = "American";
    public const string Russian = "Russian";
    public const string NorthKorean = "North Korean";

    public const int StateIdLevel = 3;
    public const int StateIdStarLevel = 5;
    public const int DriversLicenseLevel = 6;
    public const int TwoDocumentsLevel = DriversLicenseLevel;
    public const int DriversLicenseStarLevel = 8;
    public const int SocialSecurityLevel = 10;
    public const int CivicRegistryLevel = 12;

    public static int RequiredUsDocumentCount(int level)
    {
        return level >= TwoDocumentsLevel ? 2 : 1;
    }

    public static bool RequiresStar(DocumentKind kind, int level)
    {
        return kind switch
        {
            DocumentKind.StateId => level >= StateIdStarLevel,
            DocumentKind.DriversLicense => level >= DriversLicenseStarLevel,
            _ => false
        };
    }

    public static bool IsUnlocked(DocumentKind kind, int level)
    {
        return kind switch
        {
            DocumentKind.Passport => true,
            DocumentKind.StateId => level >= StateIdLevel,
            DocumentKind.DriversLicense => level >= DriversLicenseLevel,
            DocumentKind.SocialSecurity => level >= SocialSecurityLevel,
            DocumentKind.CivicRegistryCard => level >= CivicRegistryLevel,
            _ => false
        };
    }

    public static bool CanUseRegistry(string nationality, bool domestic, int level)
    {
        return domestic &&
               level >= CivicRegistryLevel &&
               nationality is American or Russian or NorthKorean;
    }

    public static bool CanPresent(DocumentKind kind, string nationality, bool domestic, int level)
    {
        if (!IsUnlocked(kind, level))
        {
            return false;
        }

        return kind switch
        {
            DocumentKind.Passport => true,
            DocumentKind.CivicRegistryCard => CanUseRegistry(nationality, domestic, level),
            _ => nationality == American
        };
    }
}