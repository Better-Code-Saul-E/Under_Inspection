using System;

namespace Under_Inspection.Data;

public sealed class EntrantRecord
{
    public int Id { get; set; }
    public int ShiftId { get; set; }
    public int SequenceNumber { get; set; }
    
    public string FullName { get; set; }
    public string Nationality { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public int Age { get; set; }
    public string SocialSecurity { get; set; }

}