using System;
using System.Collections.Generic;
using Under_Inspection.Models.Budget;
using Under_Inspection.Models.Endings;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;
using Under_Inspection.Models.Shifts;

namespace Under_Inspection.Models;

public class GameSession
{
    public const int MaxNegativeMonths = 3;
    public const int TotalMonths = 25;

    private readonly float _baseDurationSeconds;
    private readonly ScheduledMonth[] _schedule;
    private readonly BudgetBill[] _bills =
    {
        new BudgetBill("Housing", 60),
        new BudgetBill("Heating", 30),
        new BudgetBill("Clean water", 5),
        new BudgetBill("Food", 5),
        new BudgetBill("Fun", 1),
    };

    private bool _paycheckApplied;
    private Dictionary<int, Faction> _currentFactions = new Dictionary<int, Faction>();

    public int Seed { get; }
    public IReadOnlyList<BudgetBill> Bills { get; }
    public Shift CurrentShift { get; private set; }
    public int Balance { get; private set; }
    public int DeferredBillTotal { get; private set; }
    public int ConsecutiveNegativeMonths { get; private set; }
    public int MonthsCompleted { get; private set; }
    public FactionLedger Ledger { get; private set; }
    public CampaignEnding? Ending { get; private set; }

    public bool IsGameOver => ConsecutiveNegativeMonths >= MaxNegativeMonths;
    public bool IsCampaignComplete => Ending is not null && !IsGameOver;

    public bool CanCloseBudget
    {
        get
        {
            if (!_paycheckApplied || IsGameOver || IsCampaignComplete)
            {
                return false;
            }

            foreach (BudgetBill bill in _bills)
            {
                if (bill.Status == BillStatus.Due)
                {
                    return false;
                }
            }

            return true;
        }
    }



    public GameSession(SaveCheckpoint checkpoint)
    {
        if (!checkpoint.CanResume)
        {
            throw new ArgumentException(
                "The checkpoint must point to a playable month.", nameof(checkpoint));
        }

        Seed = checkpoint.Seed;
        MonthsCompleted = checkpoint.MonthsCompleted;
        Balance = checkpoint.Balance;
        DeferredBillTotal = checkpoint.DeferredBillTotal;
        ConsecutiveNegativeMonths = checkpoint.ConsecutiveNegativeMonths;
        Ledger = checkpoint.Ledger;

        _baseDurationSeconds = checkpoint.DurationSeconds;
        _schedule = MonthSchedule.Create(checkpoint.FirstInspectionDate, TotalMonths, Seed);
        Bills = Array.AsReadOnly(_bills);

        CurrentShift = CreateShift(MonthsCompleted, checkpoint.EntrantCount);
    }

    public GameSession(DateOnly inspectionDate, int entrantCount, float durationSeconds, int? seed = null)
        : this(new SaveCheckpoint(
            inspectionDate, entrantCount, durationSeconds, seed ?? Random.Shared.Next(), 0, 0, 0, 0))
    {
    }



    public SaveCheckpoint CaptureCheckpoint()
    {
        if (CurrentShift.Phase != ShiftPhase.Ready && !IsGameOver && !IsCampaignComplete)
        {
            throw new InvalidOperationException("Capture the checkpoint at a month boundary.");
        }

        return new SaveCheckpoint(
            _schedule[0].InspectionDate,
            CurrentShift.EntrantCount,
            _baseDurationSeconds,
            Seed,
            MonthsCompleted,
            Balance,
            DeferredBillTotal,
            ConsecutiveNegativeMonths)
        {
            Ledger = Ledger,
            Ending = Ending
        };
    }

    public void ApplyPaycheck()
    {
        if (_paycheckApplied || CurrentShift.Result is not ShiftResult result)
        {
            return;
        }

        FactionLedger ledger = Ledger;
        foreach (InspectionResult decision in CurrentShift.Results)
        {
            if (_currentFactions.TryGetValue(decision.EntrantId, out Faction faction))
            {
                ledger = ledger.Record(faction, decision.Submitted);
            }
        }

        int level = MonthsCompleted + 1;
        Ledger = ledger;
        Balance += result.PayCheck - DeferredBillTotal; // 1000 + DeferredBillTotal;
        DeferredBillTotal = 0;
        _paycheckApplied = true;

        Ending = EndingResolver.ResolveAfterShift(Ledger, level);
        if (Ending is not null)
        {
            MonthsCompleted = level;
        }
    }

    public bool CanExtendBill(int index)
    {
        return _paycheckApplied &&
               index >= 0 &&
               index < _bills.Length &&
               _bills[index].Status == BillStatus.Due;
    }

    public bool CanPayBill(int index)
    {
        return CanExtendBill(index) && Balance >= _bills[index].Cost;
    }

    public bool TryPayBill(int index)
    {
        if (!CanPayBill(index))
        {
            return false;
        }

        BudgetBill bill = _bills[index];
        _bills[index] = bill with { Status = BillStatus.Paid };
        Balance -= bill.Cost;
        return true;
    }

    public bool TryExtendBill(int index)
    {
        if (!CanExtendBill(index))
        {
            return false;
        }

        BudgetBill bill = _bills[index];
        _bills[index] = bill with { Status = BillStatus.Extended };
        DeferredBillTotal += bill.Cost;
        return true;
    }

    public bool TryCloseBudget()
    {
        if (!CanCloseBudget)
        {
            return false;
        }

        int completedMonths = MonthsCompleted + 1;
        int negativeMonths = Balance < 0 ? ConsecutiveNegativeMonths + 1 : 0;

        if (negativeMonths >= MaxNegativeMonths)
        {
            MonthsCompleted = completedMonths;
            ConsecutiveNegativeMonths = negativeMonths;
            Ending = CampaignEnding.BudgetFailure;
            return true;
        }

        Shift nextShift = CreateShift(completedMonths, CurrentShift.EntrantCount);
        for (int index = 0; index < _bills.Length; index++)
        {
            _bills[index] = _bills[index] with { Status = BillStatus.Due };
        }

        CurrentShift = nextShift;
        _paycheckApplied = false;
        MonthsCompleted = completedMonths;
        ConsecutiveNegativeMonths = negativeMonths;
        return true;
    }

    private Shift CreateShift(int completedMonths, int entrantCount)
    {
        int level = completedMonths + 1;
        ScheduledMonth month = _schedule[completedMonths];
        EntrantGenerator generator = new EntrantGenerator(new Random(month.RosterSeed));

        IReadOnlyList<Entrant> entrants = generator.CreateRoster(month.InspectionDate, entrantCount, level);
        InspectionRules rules = new InspectionRules(month.InspectionDate, level);
        Shift shift = new Shift(entrants, rules, GetShiftDuration(level));

        var factions = new Dictionary<int, Faction>();
        foreach (Entrant entrant in entrants)
        {
            if (entrant.Faction != Faction.None)
            {
                factions.Add(entrant.Id, entrant.Faction);
            }
        }

        _currentFactions = factions;
        return shift;
    }

    private float GetShiftDuration(int monthNumber)
    {
        float standardSeconds = monthNumber switch
        {
            <= 3 => 240f,
            <= 5 => 210f,
            <= 8 => 200f,
            <= 12 => 180f,
            <= 17 => 160f,
            <= 22 => 140f,
            <= 24 => 120f,
            // for testing
            _ => 60f
        };

        return _baseDurationSeconds * (standardSeconds / 180f); // 10f;
    }
}