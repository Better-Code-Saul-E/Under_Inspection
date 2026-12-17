using System;
using System.Collections.Generic;
using Under_Inspection.Models;
using Under_Inspection.Models.Budget;
using Under_Inspection.Models.Endings;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;
using Under_Inspection.Models.Shifts;

namespace Under_Inspection.Data;

internal static class ShiftHistory
{
    public static ShiftRecord Create(
        Shift shift, SaveSlotRecord slot, SaveCheckpoint checkpoint, IReadOnlyList<BudgetBill> bills)
    {
        if (shift.Result is not ShiftResult result ||
            shift.StartedAtUtc is not DateTime startedAt ||
            shift.EndedAtUtc is not DateTime endedAt)
        {
            throw new InvalidOperationException("Only a completed shift can be saved to history.");
        }

        var record = new ShiftRecord
        {
            CampaignSeed = slot.Seed,
            CampaignStartedAtUtc = slot.CreatedAtUtc,
            Level = shift.Level,
            InspectionDate = shift.InspectionDate,
            StartedAt = startedAt,
            EndedAt = endedAt,
            DurationSeconds = shift.DurationSeconds,
            ElapsedSeconds = shift.DurationSeconds - shift.RemainingSeconds,
            EndedByClock = result.EndedByClock,
            EntrantCount = result.EntrantCount,
            ProcessedCount = result.ProcessedCount,
            CorrectCount = result.CorrectCount,
            PayCheck = result.PayCheck,
            BalanceAfter = checkpoint.Balance,
            DeferredBillTotalAfter = checkpoint.DeferredBillTotal,
            Ending = checkpoint.Ending
        };

        var decisions = new Dictionary<int, InspectionResult>(shift.Results.Count);
        foreach (InspectionResult decision in shift.Results)
        {
            decisions.Add(decision.EntrantId, decision);
        }

        for (int index = 0; index < shift.Entrants.Count; index++)
        {
            Entrant entrant = shift.Entrants[index];
            EntrantRecord entrantRecord = CreateEntrant(
                entrant, index + 1, shift.Level, index < shift.CurrentNumber);

            if (decisions.TryGetValue(entrant.Id, out InspectionResult? decision))
            {
                entrantRecord.Inspection = CreateInspection(decision);
            }

            record.Entrants.Add(entrantRecord);
        }

        for (int index = 0; index < bills.Count; index++)
        {
            BudgetBill bill = bills[index];
            record.Bills.Add(new BudgetBillRecord
            {
                DisplayOrder = index,
                Name = bill.Name,
                Cost = bill.Cost,
                Status = bill.Status
            });
        }

        return record;
    }

    private static EntrantRecord CreateEntrant(Entrant entrant, int sequenceNumber, int level, bool wasCalled)
    {
        BoardingTicket ticket = entrant.Ticket;
        var record = new EntrantRecord
        {
            SequenceNumber = sequenceNumber,
            FullName = entrant.FullName,
            Nationality = entrant.Nationality,
            DateOfBirth = entrant.DateOfBirth,
            Age = entrant.Age,
            Faction = entrant.Faction,
            WasCalled = wasCalled,
            BoardingTicket = new BoardingTicketRecord
            {
                PassengerName = ticket.PassengerName,
                FlightNumber = ticket.FlightNumber,
                Origin = ticket.Origin,
                Destination = ticket.Destination,
                DestinationCountry = ticket.DestinationCountry,
                FlightDate = ticket.FlightDate
            }
        };

        for (int index = 0; index < entrant.Documents.Count; index++)
        {
            IdentityDocument document = entrant.Documents[index];
            bool isSocialSecurity = document.Kind == DocumentKind.SocialSecurity;
            record.Documents.Add(new DocumentRecord
            {
                DisplayOrder = index,
                Kind = document.Kind,
                Number = document.Number,
                NameOnDocument = document.NameOnDocument,
                IssuingCountry = document.IssuingCountry,
                ExpiresOn = isSocialSecurity ? null : document.ExpiresOn,
                DateOfBirth = isSocialSecurity ? null : document.DateOfBirth,
                HasRealIdStar = document.HasRealIdStar,
                SocialSecurity = document.SocialSecurity,
                SocialCreditNumber = document.SocialCreditNumber,
                NationalityOnDocument = document.NationalityOnDocument,
                AgeOnDocument = document.AgeOnDocument,
                SpyNote = FactionSignals.NoteFor(entrant, document.Kind, level)
            });
        }

        for (int index = 0; index < entrant.Appearance.Layers.Count; index++)
        {
            AppearanceLayer layer = entrant.Appearance.Layers[index];
            record.AppearanceLayers.Add(new AppearanceLayerRecord
            {
                DrawOrder = index,
                AssetKey = layer.AssetKey,
                Red = layer.Tint.R,
                Green = layer.Tint.G,
                Blue = layer.Tint.B,
                Alpha = layer.Tint.A
            });
        }

        return record;
    }

    private static InspectionLog CreateInspection(InspectionResult decision)
    {
        var log = new InspectionLog
        {
            Submitted = decision.Submitted,
            Expected = decision.Expected,
            Reason = decision.Reason,
            SubmittedAt = decision.SubmittedAtUtc
        };

        for (int index = 0; index < decision.Verdict.Violations.Count; index++)
        {
            Violation violation = decision.Verdict.Violations[index];
            log.Violations.Add(new InspectionViolationRecord
            {
                DisplayOrder = index,
                RuleId = violation.RuleId,
                Kind = violation.Kind,
                Field = violation.Field,
                Reason = violation.Reason
            });
        }

        return log;
    }
}
