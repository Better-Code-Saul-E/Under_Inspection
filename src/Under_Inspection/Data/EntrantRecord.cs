using System;
using System.Collections.Generic;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Data;

public sealed class EntrantRecord
{
    public int Id { get; set; }
    public int ShiftId { get; set; }
    public int SequenceNumber { get; set; }

    public string? FullName { get; set; }
    public string? Nationality { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public int Age { get; set; }
    public string? SocialSecurity { get; set; }
    public Faction Faction { get; set; }
    public bool WasCalled { get; set; }

    public BoardingTicketRecord? BoardingTicket { get; set; }
    public InspectionLog? Inspection { get; set; }
    public List<DocumentRecord> Documents { get; } = new();
    public List<AppearanceLayerRecord> AppearanceLayers { get; } = new();
}