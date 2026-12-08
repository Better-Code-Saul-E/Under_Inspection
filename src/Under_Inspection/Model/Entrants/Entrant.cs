using System;
using System.Collections.Generic;

namespace Under_Inspection.Models.Entrants;

public class Entrant
{
    public int Id { get; }
    public string FullName { get; }
    public string Nationality { get; }
    public DateOnly DateOfBirth { get; }
    public int Age { get; }
    public AppearanceRecipe Appearance { get; }
    public Faction Faction { get; }
    public BoardingTicket Ticket { get; }
    public IReadOnlyList<IdentityDocument> Documents { get; }



    public Entrant(int id, string fullName, string nationality, DateOnly dateOfBirth,
        int age, AppearanceRecipe appearance, BoardingTicket ticket,
        IReadOnlyList<IdentityDocument> documents, Faction faction = Faction.None)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(documents);

        Id = id;
        FullName = fullName;
        Nationality = nationality;
        DateOfBirth = dateOfBirth;
        Age = age;
        Appearance = appearance;
        Faction = faction;
        Ticket = ticket;
        Documents = new List<IdentityDocument>(documents).AsReadOnly();
    }
}