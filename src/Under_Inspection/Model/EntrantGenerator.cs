using System;
using System.Collections.Generic;

namespace Under_Inspection.Models;

public class EntrantGenerator
{
    private static readonly string[] FirstNames =
    {
        "Jeff", "Tess", "Mara", "Pia", "Nico", "Lena", "Janel", "Mika"
    };

    private static readonly string[] LastNames =
    {
        "Alder", "Orr", "Vale", "Lund", "Reed", "Park", "Bell", "Keene"
    };

    private static readonly DocumentKind[] DocumentKinds =
    {
        DocumentKind.DriversLicense,
        DocumentKind.StateId,
        DocumentKind.Passport,
        DocumentKind.SocialSecurity,
        DocumentKind.CivicRegistryCard
    };

    private static readonly (string Nationality, string IssuingCountry)[] PassportCountries =
    {
        ("American", "USA"),
        ("Russian", "Russia"),
        ("North Korean", "North Korea")
    };

    private readonly Random _random;



    public EntrantGenerator(Random random)
    {
        _random = random;
    }



    public IReadOnlyList<Entrant> CreateRoster(DateOnly inspectionDate, int entrantCount = 20)
    {
        var entrants = new List<Entrant>(entrantCount);
        var appearanceGenerator = new AppearanceGenerator(_random);

        DateOnly oldestBirthDate = inspectionDate.AddYears(-75);
        DateOnly youngestBirthDate = inspectionDate.AddYears(-18);
        int birthDateCount = youngestBirthDate.DayNumber - oldestBirthDate.DayNumber + 1;

        for (int index = 0; index < entrantCount; index++)
        {
            int id = index + 1;
            string firstName = FirstNames[_random.Next(FirstNames.Length)];
            string lastName = LastNames[_random.Next(LastNames.Length)];
            string fullName = $"{firstName} {lastName}";

            DateOnly birthDate = oldestBirthDate.AddDays(_random.Next(birthDateCount));
            int age = inspectionDate.Year - birthDate.Year;
            if (birthDate.AddYears(age) > inspectionDate)
            {
                age--;
            }

            DocumentKind kind = DocumentKinds[_random.Next(DocumentKinds.Length)];
            var (nationality, issuingCountry) = kind == DocumentKind.Passport
                ? PassportCountries[_random.Next(PassportCountries.Length)]
                : ("American", "USA");

            string socialSecurity = $"SS-{id:D4}";
            bool isRegistryCard = kind == DocumentKind.CivicRegistryCard;
            bool hasRealIdStar = kind is DocumentKind.DriversLicense or DocumentKind.StateId;
            DateOnly expiresOn = inspectionDate.AddDays(_random.Next(30, 366));

            string? printedSocialSecurity = kind == DocumentKind.SocialSecurity
                ? socialSecurity : null;
            string? socialCreditNumber = isRegistryCard
                ? _random.Next(10_000_000).ToString("D7") : null;

            if (_random.Next(3) == 0)
            {
                switch (kind)
                {
                    case DocumentKind.DriversLicense:
                    case DocumentKind.StateId:
                        hasRealIdStar = false;
                        break;

                    case DocumentKind.Passport:
                        expiresOn = inspectionDate.AddDays(-_random.Next(1, 31));
                        break;

                    case DocumentKind.SocialSecurity:
                        printedSocialSecurity = socialSecurity[..^1];
                        break;

                    case DocumentKind.CivicRegistryCard:
                        socialCreditNumber = _random.Next(1_000_000).ToString("D6");
                        break;
                }
            }

            var document = new IdentityDocument(
                kind: kind,
                number: $"DOC-{id:D3}",
                nameOnDocument: fullName,
                issuingCountry: issuingCountry,
                hasRealIdStar: hasRealIdStar,
                expiresOn: expiresOn,
                socialSecurity: printedSocialSecurity,
                nationalityOnDocument: isRegistryCard ? nationality : null,
                dateOfBirth: birthDate,
                socialCreditNumber: socialCreditNumber,
                ageOnDocument: isRegistryCard ? age : null);

            entrants.Add(new Entrant(
                id: id,
                fullName: fullName,
                document: document,
                appearance: appearanceGenerator.Generate(),
                nationality: nationality,
                dateOfBirth: birthDate,
                socialSecurity: socialSecurity,
                age: age));
        }

        return entrants.AsReadOnly();
    }
}