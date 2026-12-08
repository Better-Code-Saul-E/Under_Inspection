namespace Under_Inspection.Models.Shifts;

public sealed record ShiftResult
{
    private const int PayPerCorrectDecision = 10;
    private const int PenaltyPerIncorrectDecision = 6;

    public int EntrantCount { get; }
    public int ProcessedCount { get; }
    public int CorrectCount { get; }
    public bool EndedByClock { get; }

    public int IncorrectCount => ProcessedCount - CorrectCount;
    public int unprocssedCount => EntrantCount - ProcessedCount;

    public int PayCheck
    {
        get
        {
            int earned = CorrectCount * PayPerCorrectDecision;
            int penalty = IncorrectCount * PenaltyPerIncorrectDecision;

            return earned - penalty;
        }
    }



    public ShiftResult(int entrantCount, int processedCount, int correctClock, bool endedByClock)
    {
        EntrantCount = entrantCount;
        ProcessedCount = processedCount;
        CorrectCount = correctClock;
        EndedByClock = endedByClock;
    }

}
