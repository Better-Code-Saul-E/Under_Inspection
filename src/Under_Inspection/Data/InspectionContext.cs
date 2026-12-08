using Microsoft.EntityFrameworkCore;
using Under_Inspection.Models;

namespace Under_Inspection.Data;

public sealed class InspectionContext : DbContext
{
    public DbSet<ShiftRecord> Shifts => Set<ShiftRecord>();
    public DbSet<EntrantRecord> Entrants => Set<EntrantRecord>();
    public DbSet<DocumentRecord> Documents => Set<DocumentRecord>();
    public DbSet<AppearanceLayerRecord> AppearanceLayers => Set<AppearanceLayerRecord>();
    public DbSet<InspectionLog> InspectionLogs => Set<InspectionLog>();
    public DbSet<SaveSlotRecord> SaveSlots => Set<SaveSlotRecord>();
    


    public InspectionContext(DbContextOptions<InspectionContext> options) : base(options)
    {

    }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EntrantRecord>().HasOne<ShiftRecord>()
            .WithMany().HasForeignKey(e => e.ShiftId);

        modelBuilder.Entity<DocumentRecord>().HasOne(d => d.Entrant)
            .WithOne().HasForeignKey<DocumentRecord>(d => d.EntrantId);

        modelBuilder.Entity<AppearanceLayerRecord>().HasOne(l => l.Entrant)
            .WithMany().HasForeignKey(l => l.EntrantId);

        modelBuilder.Entity<InspectionLog>().HasOne(l => l.Entrant)
            .WithOne().HasForeignKey<InspectionLog>(l => l.EntrantId);


        modelBuilder.Entity<AppearanceLayerRecord>()
            .HasKey(layer => new { layer.EntrantId, layer.DrawOrder });

        modelBuilder.Entity<EntrantRecord>()
            .HasIndex(entrant => new { entrant.ShiftId, entrant.SequenceNumber })
            .IsUnique();
    }
}