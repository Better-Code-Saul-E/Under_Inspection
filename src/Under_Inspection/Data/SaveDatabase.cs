using System;
using System.Data.Common;
using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Under_Inspection.Models;
using Under_Inspection.Models.Endings;

namespace Under_Inspection.Data;

public sealed class SaveDatabase
{
    private const int SlotId = 1;
    private const int SaveVersion = 1;

    private readonly DbContextOptions<InspectionContext> _options;

    public string DatabasePath { get; }

    public SaveDatabase()
    {
        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Under_Inspection");

        Directory.CreateDirectory(directory);
        DatabasePath = Path.Combine(directory, "under_inspection.db");

        string connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            ForeignKeys = true
        }.ToString();

        _options = new DbContextOptionsBuilder<InspectionContext>()
            .UseSqlite(connectionString)
            .Options;
    }

    public void Initialize()
    {
        using InspectionContext context = new(_options);
        context.Database.Migrate();
        context.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS CampaignFactionState (
                SlotId INTEGER NOT NULL PRIMARY KEY,
                CampaignSeed INTEGER NOT NULL,
                MonthsCompleted INTEGER NOT NULL,
                UsAllowed INTEGER NOT NULL,
                UsDenied INTEGER NOT NULL,
                EuAllowed INTEGER NOT NULL,
                EuDenied INTEGER NOT NULL,
                ChineseAllowed INTEGER NOT NULL,
                ChineseDenied INTEGER NOT NULL,
                Ending INTEGER NULL
            );
            """);
    }

    public void SaveCheckpoint(SaveCheckpoint checkpoint, bool newGame = false)
    {
        using InspectionContext context = new(_options);
        using IDbContextTransaction transaction = context.Database.BeginTransaction();

        SaveSlotRecord? slot = context.SaveSlots.Find(SlotId);
        if (slot is null)
        {
            slot = new SaveSlotRecord { Id = SlotId, CreatedAtUtc = DateTime.UtcNow };
            context.SaveSlots.Add(slot);
        }
        else
        {
            if (slot.Version != SaveVersion)
            {
                throw new InvalidOperationException("The save uses a different format version.");
            }

            if (newGame)
            {
                slot.CreatedAtUtc = DateTime.UtcNow;
            }
        }

        slot.Version = SaveVersion;
        slot.FirstInspectionDate = checkpoint.FirstInspectionDate;
        slot.EntrantCount = checkpoint.EntrantCount;
        slot.DurationSeconds = checkpoint.DurationSeconds;
        slot.Seed = checkpoint.Seed;
        slot.MonthsCompleted = checkpoint.MonthsCompleted;
        slot.Balance = checkpoint.Balance;
        slot.DeferredBillTotal = checkpoint.DeferredBillTotal;
        slot.ConsecutiveNegativeMonths = checkpoint.ConsecutiveNegativeMonths;
        context.SaveChanges();

        FactionLedger ledger = checkpoint.Ledger;
        context.Database.ExecuteSqlInterpolated($"""
            INSERT INTO CampaignFactionState (
                SlotId, CampaignSeed, MonthsCompleted,
                UsAllowed, UsDenied, EuAllowed, EuDenied, ChineseAllowed, ChineseDenied, Ending
            ) VALUES (
                {SlotId}, {checkpoint.Seed}, {checkpoint.MonthsCompleted},
                {ledger.UsLoyalists.Allowed}, {ledger.UsLoyalists.Denied},
                {ledger.EuSpies.Allowed}, {ledger.EuSpies.Denied},
                {ledger.ChineseSpies.Allowed}, {ledger.ChineseSpies.Denied}, {(int?)checkpoint.Ending}
            )
            ON CONFLICT(SlotId) DO UPDATE SET
                CampaignSeed = excluded.CampaignSeed,
                MonthsCompleted = excluded.MonthsCompleted,
                UsAllowed = excluded.UsAllowed,
                UsDenied = excluded.UsDenied,
                EuAllowed = excluded.EuAllowed,
                EuDenied = excluded.EuDenied,
                ChineseAllowed = excluded.ChineseAllowed,
                ChineseDenied = excluded.ChineseDenied,
                Ending = excluded.Ending;
            """);

        transaction.Commit();
    }

    public SaveCheckpoint? LoadCheckpoint()
    {
        using InspectionContext context = new(_options);
        using IDbContextTransaction transaction = context.Database.BeginTransaction();

        SaveSlotRecord? slot = context.SaveSlots.Find(SlotId);
        if (slot is null || slot.Version != SaveVersion)
        {
            return null;
        }

        var (ledger, ending) = LoadFactionState(context, transaction, slot);
        var checkpoint = new SaveCheckpoint(
            slot.FirstInspectionDate,
            slot.EntrantCount,
            slot.DurationSeconds,
            slot.Seed,
            slot.MonthsCompleted,
            slot.Balance,
            slot.DeferredBillTotal,
            slot.ConsecutiveNegativeMonths)
        {
            Ledger = ledger,
            Ending = ending
        };

        transaction.Commit();
        return checkpoint.CanResume ? checkpoint : null;
    }

    private static (FactionLedger Ledger, CampaignEnding? Ending) LoadFactionState(
        InspectionContext context, IDbContextTransaction transaction, SaveSlotRecord slot)
    {
        using DbCommand command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = """
            SELECT UsAllowed, UsDenied, EuAllowed, EuDenied, ChineseAllowed, ChineseDenied, Ending
            FROM CampaignFactionState
            WHERE SlotId = $slot AND CampaignSeed = $seed AND MonthsCompleted = $level;
            """;
        AddIntParameter(command, "$slot", slot.Id);
        AddIntParameter(command, "$seed", slot.Seed);
        AddIntParameter(command, "$level", slot.MonthsCompleted);

        using DbDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return (default, null);
        }

        var ledger = new FactionLedger(
            new FactionTally(reader.GetInt32(0), reader.GetInt32(1)),
            new FactionTally(reader.GetInt32(2), reader.GetInt32(3)),
            new FactionTally(reader.GetInt32(4), reader.GetInt32(5)));
        CampaignEnding? ending = reader.IsDBNull(6) ? null : (CampaignEnding)reader.GetInt32(6);
        return (ledger, ending);
    }

    private static void AddIntParameter(DbCommand command, string name, int value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}

