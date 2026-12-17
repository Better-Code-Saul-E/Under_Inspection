using System;
using System.Collections.Generic;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;

namespace Under_Inspection.Models.Shifts;

public class Shift
{
    private List<Entrant> _entrants;
    private int _currentIndex = -1;
    private List<InspectionResult> _results;
    private InspectionRules _rules;

    public ShiftPhase Phase { get; private set; }
    public IReadOnlyList<Entrant> Entrants { get; }
    public IReadOnlyList<InspectionResult> Results { get; }
    public float DurationSeconds { get; }
    public float RemainingSeconds { get; private set; }
    public DateTime? StartedAtUtc { get; private set; }
    public DateTime? EndedAtUtc { get; private set; }
    public ShiftResult? Result { get; private set; }

    public Entrant? CurrentEntrant => Phase == ShiftPhase.Reviewing || Phase == ShiftPhase.BetweenEntrants
            ? _entrants[_currentIndex] : null;
    public bool IsFinished => Phase == ShiftPhase.Finished;
    public DateOnly InspectionDate => _rules.InspectionDate;
    public int EntrantCount => _entrants.Count;
    public int CurrentNumber => _currentIndex + 1;
    public bool EndedByClock => Result?.EndedByClock ?? false;
    public string RulebookText => _rules.RulebookText;
    public int Level => _rules.Level;



    public Shift(IEnumerable<Entrant> entrants, InspectionRules rules, float durationSeconds)
    {
        _entrants = new List<Entrant>(entrants);
        Entrants = _entrants.AsReadOnly();
        _rules = rules;

        _results = new List<InspectionResult>();
        Results = _results.AsReadOnly();

        DurationSeconds = durationSeconds;
        RemainingSeconds = durationSeconds;

        Phase = ShiftPhase.Ready;

        if (EntrantCount == 0)
        {
            Finish(false);
        }
    }



    public bool TryCallNext()
    {
        if ((Phase != ShiftPhase.Ready) && (Phase != ShiftPhase.BetweenEntrants))
        {
            return false;
        }

        StartedAtUtc ??= DateTime.UtcNow;
        _currentIndex += 1;
        Phase = ShiftPhase.Reviewing;
        return true;
    }

    public bool TrySubmit(int entrantId, Decision submitted, out InspectionResult? result)
    {
        Entrant? entrant = CurrentEntrant;
        if (entrant is null || entrant.Id != entrantId || Phase != ShiftPhase.Reviewing)
        {
            result = null;
            return false;
        }

        InspectionVerdict verdict = _rules.Evaluate(entrant);

        result = new InspectionResult(entrantId, submitted, verdict);
        _results.Add(result);

        if (CurrentNumber == EntrantCount)
        {
            Finish(false);
        }
        else
        {
            Phase = ShiftPhase.BetweenEntrants;
        }

        return true;
    }

    public void Advance(float deltaSeconds)
    {
        bool isClockRunning = Phase == ShiftPhase.Reviewing || Phase == ShiftPhase.BetweenEntrants;

        if (!isClockRunning || !float.IsFinite(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        RemainingSeconds = MathF.Max(0f, RemainingSeconds - deltaSeconds);

        if (RemainingSeconds == 0f)
        {
            Finish(true);
        }
    }

    private void Finish(bool endedByClock)
    {
        int correctCount = 0;

        foreach (InspectionResult decision in _results)
        {
            if (decision.IsCorrect)
            {
                correctCount += 1;
            }
        }

        DateTime endedAt = DateTime.UtcNow;
        StartedAtUtc ??= endedAt;
        EndedAtUtc = endedAt;
        Result = new ShiftResult(EntrantCount, _results.Count, correctCount, endedByClock);
        Phase = ShiftPhase.Finished;
    }
}
