namespace Core2D.Core.Timing;

public readonly record struct FrameTime
{
    public float RawDeltaSeconds { get; init; }
    public float UnscaledDeltaSeconds { get; init; }
    public float DeltaSeconds { get; init; }
    public long Tick { get; init; }



    public FrameTime(float rawDeltaSeconds, float unscaledDeltaSeconds, float deltaSeconds, long tick)
    {
        RawDeltaSeconds = rawDeltaSeconds;
        UnscaledDeltaSeconds = unscaledDeltaSeconds;
        DeltaSeconds = deltaSeconds;
        Tick = tick;
    }
}