using Microsoft.EntityFrameworkCore;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Data;

public sealed class InspectionContext : DbContext
{
    public DbSet<ShiftRecord> Shifts => Set<ShiftRecord>();
    public DbSet<EntrantRecord> Entrants => Set<EntrantRecord>();
    public DbSet<DocumentRecord> Documents => Set<DocumentRecord>();
    public DbSet<BoardingTicketRecord> BoardingTickets => Set<BoardingTicketRecord>();
    public DbSet<AppearanceLayerRecord> AppearanceLayers => Set<AppearanceLayerRecord>();
    public DbSet<InspectionLog> InspectionLogs => Set<InspectionLog>();
    public DbSet<InspectionViolationRecord> InspectionViolations => Set<InspectionViolationRecord>();
    public DbSet<BudgetBillRecord> BudgetBills => Set<BudgetBillRecord>();
    public DbSet<SaveSlotRecord> SaveSlots => Set<SaveSlotRecord>();
    


    public InspectionContext(DbContextOptions<InspectionContext> options) : base(options)
    {

    }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var shifts = modelBuilder.Entity<ShiftRecord>();
        shifts.HasIndex(shift => new { shift.CampaignStartedAtUtc, shift.CampaignSeed, shift.Level })
            .IsUnique();
        shifts.Property(shift => shift.Ending).HasConversion<string>();

        var entrants = modelBuilder.Entity<EntrantRecord>();
        entrants.HasOne<ShiftRecord>()
            .WithMany(shift => shift.Entrants).HasForeignKey(entrant => entrant.ShiftId);
        entrants.HasIndex(entrant => new { entrant.ShiftId, entrant.SequenceNumber }).IsUnique();
        entrants.Property(entrant => entrant.Faction)
            .HasConversion<string>().HasDefaultValue(Faction.None);

        var documents = modelBuilder.Entity<DocumentRecord>();
        documents.HasOne(document => document.Entrant)
            .WithMany(entrant => entrant.Documents).HasForeignKey(document => document.EntrantId);
        documents.HasIndex(document => new { document.EntrantId, document.DisplayOrder }).IsUnique();
        documents.Property(document => document.Kind).HasConversion<string>();

        var tickets = modelBuilder.Entity<BoardingTicketRecord>();
        tickets.HasKey(ticket => ticket.EntrantId);
        tickets.HasOne<EntrantRecord>()
            .WithOne(entrant => entrant.BoardingTicket)
            .HasForeignKey<BoardingTicketRecord>(ticket => ticket.EntrantId);

        var layers = modelBuilder.Entity<AppearanceLayerRecord>();
        layers.HasKey(layer => new { layer.EntrantId, layer.DrawOrder });
        layers.HasOne(layer => layer.Entrant)
            .WithMany(entrant => entrant.AppearanceLayers).HasForeignKey(layer => layer.EntrantId);

        var inspections = modelBuilder.Entity<InspectionLog>();
        inspections.HasOne(log => log.Entrant)
            .WithOne(entrant => entrant.Inspection).HasForeignKey<InspectionLog>(log => log.EntrantId);
        inspections.Property(log => log.Submitted).HasConversion<string>();
        inspections.Property(log => log.Expected).HasConversion<string>();

        var violations = modelBuilder.Entity<InspectionViolationRecord>();
        violations.HasKey(violation => new { violation.InspectionLogId, violation.DisplayOrder });
        violations.HasOne<InspectionLog>()
            .WithMany(log => log.Violations).HasForeignKey(violation => violation.InspectionLogId);
        violations.Property(violation => violation.Kind).HasConversion<string>();
        violations.Property(violation => violation.Field).HasConversion<string>();

        var bills = modelBuilder.Entity<BudgetBillRecord>();
        bills.HasKey(bill => new { bill.ShiftId, bill.DisplayOrder });
        bills.HasOne<ShiftRecord>()
            .WithMany(shift => shift.Bills).HasForeignKey(bill => bill.ShiftId);
        bills.Property(bill => bill.Status).HasConversion<string>();
    }
}