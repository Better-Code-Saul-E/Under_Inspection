using System;
using System.Collections.Generic;
using System.Globalization;
using Under_Inspection.Models.Endings;

namespace Under_Inspection.Models.Entrants;

public class EntrantGenerator
{
    private static readonly (string Nationality, string Country)[] ForeignNationalities =
    {   
        // North America
        ("Canadian", "Canada"),
        ("Mexican", "Mexico"),

        // European Union
        ("French", "France"),
        ("German", "Germany"),
        ("Italian", "Italy"),
        ("Spanish", "Spain"),
        ("Portuguese", "Portugal"),
        ("Dutch", "Netherlands"),
        ("Polish", "Poland"),
        ("Swedish", "Sweden"),
        ("Irish", "Ireland"),
        ("Greek", "Greece"),

        // United Kingdom and Russia
        ("British", "United Kingdom"),
        (DocumentProgression.Russian, "Russia"),

        // Asia
        (DocumentProgression.NorthKorean, "North Korea"),
        ("South Korean", "South Korea"),
        ("Chinese", "China"),
        ("Japanese", "Japan"),
        ("Indian", "India"),
        ("Filipino", "Philippines"),
        ("Vietnamese", "Vietnam"),
        ("Thai", "Thailand"),
        ("Indonesian", "Indonesia"),

        // South America
        ("Brazilian", "Brazil"),
        ("Argentine", "Argentina"),
        ("Chilean", "Chile"),
        ("Colombian", "Colombia"),
        ("Peruvian", "Peru"),
        ("Ecuadorian", "Ecuador"),

        // Oceania
        ("Australian", "Australia"),

            // Africa
        ("Egyptian", "Egypt"),
        ("Moroccan", "Morocco"),
        ("Ghanaian", "Ghana"),
        ("Nigerian", "Nigeria"),
        ("Senegalese", "Senegal"),
        ("Cameroonian", "Cameroon"),
        ("Ethiopian", "Ethiopia"),
        ("Kenyan", "Kenya"),
        ("Tanzanian", "Tanzania"),
        ("South African", "South Africa"),
    };

    private static readonly string[] DomesticDestinations =
    {
        "Detroit (DTW)", "Denver (DEN)", "New York (JFK)", "Seattle (SEA)"
    };

    private static readonly (string City, string Country)[] InternationalDestinations =
    {
        ("Moscow", "Russia"),
        ("Pyongyang", "North Korea"),
        ("Paris (CDG)", "France"),
        ("Toronto (YYZ)", "Canada")
    };

    private static readonly DocumentKind[] UsDocuments =
    {
        DocumentKind.Passport,
        DocumentKind.StateId,
        DocumentKind.DriversLicense,
        DocumentKind.SocialSecurity
    };

    private readonly Random _random;



    public EntrantGenerator(Random random)
    {
        _random = random;
    }



    public IReadOnlyList<Entrant> CreateRoster(DateOnly inspectionDate, int entrantCount = 10, int level = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);

        var entrants = new List<Entrant>(entrantCount);
        Faction[] assignments = AssignFactions(level, entrantCount);
        var appearanceGenerator = new AppearanceGenerator(_random);
        DateOnly oldestBirthDate = inspectionDate.AddYears(-75);
        DateOnly youngestBirthDate = inspectionDate.AddYears(-18);
        int birthDateCount = youngestBirthDate.DayNumber - oldestBirthDate.DayNumber + 1;

        for (int index = 0; index < entrantCount; index++)
        {
            DateOnly birthDate = oldestBirthDate.AddDays(_random.Next(birthDateCount));
            int age = inspectionDate.Year - birthDate.Year;
            if (birthDate.AddYears(age) > inspectionDate)
            {
                age--;
            }

            Faction faction = assignments[index];
            var (nationality, country) = ChooseNationality(faction);
            string fullName = EntrantNames.CreateFullName(_random, nationality);


            bool introduceFlaw = _random.Next(3) == 0;
            BoardingTicket ticket = CreateTicket(fullName, nationality, inspectionDate, introduceFlaw);
            List<DocumentKind> kinds = ChooseDocuments(nationality, ticket.IsDomestic, level);
            bool prohibitedTrip = nationality == DocumentProgression.American && !ticket.IsDomestic;
            int flawIndex = introduceFlaw && !prohibitedTrip ? _random.Next(kinds.Count) : -1;

            int id = index + 1;
            var documents = new List<IdentityDocument>(kinds.Count);
            for (int documentIndex = 0; documentIndex < kinds.Count; documentIndex++)
            {
                documents.Add(CreateDocument(
                    kinds[documentIndex], id, fullName, nationality, country,
                    birthDate, age, inspectionDate, documentIndex == flawIndex));
            }

            entrants.Add(new Entrant(
                id, fullName, nationality, birthDate, age,
                appearanceGenerator.Generate(), ticket, documents, faction));
        }

        return entrants.AsReadOnly();
    }

    private Faction[] AssignFactions(int level, int entrantCount)
    {
        var assignments = new Faction[entrantCount];
        var spies = new List<Faction>();
        bool loyalistsActive = EndingResolver.IsFactionActive(Faction.UsLoyalist, level);
        bool europeanActive = EndingResolver.IsFactionActive(Faction.EuSpy, level);
        bool chineseActive = EndingResolver.IsFactionActive(Faction.ChineseSpy, level);

        if (loyalistsActive)
        {
            spies.Add(Faction.UsLoyalist);
        }

        if (europeanActive)
        {
            spies.Add(Faction.EuSpy);
        }

        if (chineseActive)
        {
            spies.Add(Faction.ChineseSpy);
        }

        if (loyalistsActive)
        {
            spies.Add(Faction.UsLoyalist);
        }

        if (europeanActive)
        {
            spies.Add(Faction.EuSpy);
        }

        if (chineseActive && level % 2 == 0)
        {
            spies.Add(Faction.ChineseSpy);
        }

        // Keep the spies within reach of a timed shift, even with a roster of 100.
        int earlyCount = Math.Min(entrantCount, 8);
        var openSlots = new List<int>(earlyCount);
        for (int index = 0; index < earlyCount; index++)
        {
            openSlots.Add(index);
        }

        foreach (Faction faction in spies)
        {
            if (openSlots.Count == 0)
            {
                break;
            }

            int pick = _random.Next(openSlots.Count);
            assignments[openSlots[pick]] = faction;
            openSlots.RemoveAt(pick);
        }

        return assignments;
    }

    private (string Nationality, string Country) ChooseNationality(Faction faction)
    {
        return faction switch
        {
            Faction.UsLoyalist => (DocumentProgression.American, DocumentProgression.UnitedStates),
            Faction.EuSpy => ("French", "France"),
            Faction.ChineseSpy => ("Chinese", "China"),
            _ => _random.Next(5) < 3
                ? (DocumentProgression.American, DocumentProgression.UnitedStates)
                : ForeignNationalities[_random.Next(ForeignNationalities.Length)]
        };
    }

    private BoardingTicket CreateTicket(
        string name, string nationality, DateOnly inspectionDate, bool introduceFlaw)
    {
        bool international = nationality switch
        {
            DocumentProgression.American => introduceFlaw && _random.Next(4) == 0,
            DocumentProgression.Russian or DocumentProgression.NorthKorean => _random.Next(3) == 0,
            _ => false
        };

        var (destination, country) = international
            ? InternationalDestinations[_random.Next(InternationalDestinations.Length)]
            : (DomesticDestinations[_random.Next(DomesticDestinations.Length)], DocumentProgression.UnitedStates);

        return new BoardingTicket(
            name, $"DT{_random.Next(100, 1000)}", "Chicago O'Hare",
            destination, country, inspectionDate);
    }

    private List<DocumentKind> ChooseDocuments(string nationality, bool domestic, int level)
    {
        if (DocumentProgression.CanUseRegistry(nationality, domestic, level) && _random.Next(4) == 0)
        {
            return new List<DocumentKind> { DocumentKind.CivicRegistryCard };
        }

        if (nationality != DocumentProgression.American)
        {
            return new List<DocumentKind> { DocumentKind.Passport };
        }

        var available = new List<DocumentKind>();
        foreach (DocumentKind kind in UsDocuments)
        {
            if (DocumentProgression.IsUnlocked(kind, level))
            {
                available.Add(kind);
            }
        }

        int required = DocumentProgression.RequiredUsDocumentCount(level);
        var chosen = new List<DocumentKind>(required);
        while (chosen.Count < required)
        {
            int index = _random.Next(available.Count);
            chosen.Add(available[index]);
            available.RemoveAt(index);
        }

        return chosen;
    }

    private IdentityDocument CreateDocument(
        DocumentKind kind, int id, string fullName, string nationality, string country,
        DateOnly birthDate, int age, DateOnly inspectionDate, bool flawed)
    {
        bool isRegistry = kind == DocumentKind.CivicRegistryCard;
        bool hasStar = kind is DocumentKind.StateId or DocumentKind.DriversLicense;
        DateOnly expiresOn = inspectionDate.AddDays(_random.Next(30, 366));
        string? socialSecurity = kind == DocumentKind.SocialSecurity
            ? _random.Next(1_000_000_000).ToString("D9", CultureInfo.InvariantCulture)
            : null;
        string? socialCredit = isRegistry
            ? _random.Next(10_000_000).ToString("D7", CultureInfo.InvariantCulture)
            : null;

        if (flawed)
        {
            switch (kind)
            {
                case DocumentKind.StateId:
                case DocumentKind.DriversLicense:
                    hasStar = false;
                    break;
                case DocumentKind.Passport:
                    expiresOn = inspectionDate.AddDays(-_random.Next(1, 31));
                    break;
                case DocumentKind.SocialSecurity:
                    socialSecurity = socialSecurity![..^1];
                    break;
                case DocumentKind.CivicRegistryCard:
                    socialCredit = socialCredit![..^1];
                    break;
            }
        }

        return new IdentityDocument(
            kind: kind,
            number: $"DOC-{id:D3}",
            nameOnDocument: fullName,
            issuingCountry: country,
            hasRealIdStar: hasStar,
            expiresOn: expiresOn,
            socialSecurity: socialSecurity,
            nationalityOnDocument: isRegistry || kind == DocumentKind.Passport ? nationality : null,
            dateOfBirth: birthDate,
            socialCreditNumber: socialCredit,
            ageOnDocument: isRegistry ? age : null);
    }
}