using System;

namespace Under_Inspection.Models.Entrants;

public sealed record BoardingTicket
{
    public string PassengerName { get; }
    public string FlightNumber { get; }
    public string Origin { get; }
    public string Destination { get; }
    public string DestinationCountry { get; }
    public DateOnly FlightDate { get; }

    public bool IsDomestic => DestinationCountry == DocumentProgression.UnitedStates;



    public BoardingTicket(string passengerName, string flightNumber, string origin,
        string destination, string destinationCountry, DateOnly flightDate)
    {
        PassengerName = passengerName;
        FlightNumber = flightNumber;
        Origin = origin;
        Destination = destination;
        DestinationCountry = destinationCountry;
        FlightDate = flightDate;
    }
}
