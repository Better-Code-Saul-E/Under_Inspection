using System;

namespace Under_Inspection.Models;

public class Entrant
{
    public int Id { get; }
    public AppearanceRecipe Appearance { get; }
    public IdentityDocument Document { get; }

    public string FullName { get; }
    public string Nationality { get; }
    public string SocialSecurity { get; }
    public int Age { get; }
    public DateOnly DateOfBirth { get; }



    public Entrant(int id, string fullName, IdentityDocument document, AppearanceRecipe appearance,
        string nationality, DateOnly dateOfBirth, string socialSecurity, int age)
    {
        Id = id;
        FullName = fullName;
        Document = document;
        Appearance = appearance;
        Nationality = nationality;
        DateOfBirth = dateOfBirth;
        SocialSecurity = socialSecurity;
        Age = age;
    }
}