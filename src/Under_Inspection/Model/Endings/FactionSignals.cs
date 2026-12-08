using System;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Models.Endings;

public static class FactionSignals
{
    private static readonly string[] LoyalistNotes =
{
    "Don't you remember the American dream?",
    "You used to own your life before the borders closed.",
    "Remember when a paycheck actually belonged to you?",
    "Your son deserves to grow up free, not behind a quota.",
    "We still remember what this country was before 2034.",
    "Don't let them make you forget what freedom felt like.",
    "This isn't living, and you know it.",
    "Help us bring back the country you grew up in."
    };

    private static readonly string[] EuropeanNotes =
    {
    "We knew Washington wouldn't hold forever, let us help you now.",
    "Everyone in Europe saw the collapse coming. You don't have to go down with it.",
    "Your government failed you, Inspector. We can actually get you out.",
    "We warned you people years ago, and we're still willing to help.",
    "It was only a matter of time before America fell. Let us clean up the mess.",
    "You shouldn't have to suffer for a country that couldn't defend itself.",
    "We have the resources to rebuild what your leaders threw away.",
    "Let us through, and we'll pull you out of this ruin."
    };

    private static readonly string[] ChineseNotes =
    {
    "I'm only here to help make things easier for you and your boy.",
    "You've been carrying too much weight alone. Let us take care of you.",
    "We just want to bring some peace and stability back to your home.",
    "You don't have to struggle for basic heat and water anymore.",
    "Consider us friends, Inspector. We're here to help you through this.",
    "Let us lend a hand so you can finally get some rest.",
    "A hard worker like you deserves someone looking out for them.",
    "We're here to help, not to make your life harder."
    };

    public static string? NoteFor(Entrant entrant, DocumentKind kind, int level)
    {
        string[]? notes = entrant.Faction switch
        {
            Faction.UsLoyalist => LoyalistNotes,
            Faction.EuSpy => EuropeanNotes,
            Faction.ChineseSpy => ChineseNotes,
            _ => null
        };

        int documentCount = entrant.Documents.Count;
        if (notes is null || documentCount == 0 || !EndingResolver.IsFactionActive(entrant.Faction, level))
        {
            return null;
        }

        long selection = Math.Abs((long)entrant.Id + entrant.Ticket.FlightDate.DayNumber);
        int documentIndex = (int)(selection % documentCount);
        if (entrant.Documents[documentIndex].Kind != kind)
        {
            return null;
        }

        int noteIndex = (int)(selection / documentCount % notes.Length);
        return notes[noteIndex];
    }
}