namespace Core2D.Core.Timing;

public readonly record struct TimerTick
{
    public float SecondsAfterScheduledFire { get; init; }
    public int FireIndex { get; init; }



    public TimerTick(float secondsAfterScheduledFire, int fireIndex)
    {
        SecondsAfterScheduledFire = secondsAfterScheduledFire;
        FireIndex = fireIndex;
    }
}