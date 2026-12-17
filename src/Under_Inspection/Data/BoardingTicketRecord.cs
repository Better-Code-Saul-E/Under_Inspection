using System;

namespace Under_Inspection.Data;

public sealed class BoardingTicketRecord
{
    public int EntrantId { get; set; }
    public string PassengerName { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string DestinationCountry { get; set; } = string.Empty;
    public DateOnly FlightDate { get; set; }
}