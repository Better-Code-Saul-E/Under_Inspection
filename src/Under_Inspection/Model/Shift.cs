using System;
using System.Collections.Generic;

namespace Under_Inspection.Models;

public class Shift
{
    private List<Entrant> _entrants;
    private int _currentIndex = 0;
    private List<InspectionResult> _results;
    private InspectionRules _rules;

    public Entrant? CurrentEntrant => _currentIndex < _entrants.Count ? _entrants[_currentIndex] : null;
    public bool IsFinished => CurrentEntrant is null;
    public DateOnly InspectionDate => _rules.InspectionDate;
    public IReadOnlyList<InspectionResult> Results { get; }



    public Shift(IEnumerable<Entrant> entrants, InspectionRules rules)
    {
        _entrants = new List<Entrant>(entrants);
        _rules = rules;

        _results = new List<InspectionResult>();
        Results = _results.AsReadOnly();
    }



    public bool TrySubmit(int entrantId, Decision submitted, out InspectionResult? result)
    {
        Entrant entrant = CurrentEntrant;
        if (entrant is null || entrant.Id != entrantId)
        {
            result = null;
            return false;
        }

        (Decision Expected, string Reason) = _rules.Evaluate(entrant);

        result = new InspectionResult(entrantId, submitted, Expected, Reason);
        _results.Add(result);
        _currentIndex += 1;

        return true;
    }
}