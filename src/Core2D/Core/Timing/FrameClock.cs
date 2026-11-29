using System;

namespace Core2D.Core.Timing;

public sealed class FrameClock
{
    private float _timeScale = 1f;
    private float _maxDeltaSeconds = 0.05f;

    public long Tick { get; private set; }
    public bool IsPaused { get; set; }

    public float TimeScale
    {
        get => _timeScale;
        set
        {
            if (!float.IsFinite(value) || value < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), value, "Time scale must be finite and non-negative.");
            }

            _timeScale = value;
        }
    }

    public float MaxDeltaSeconds
    {
        get => _maxDeltaSeconds;
        set
        {
            if (!float.IsFinite(value) || value <= 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), value, "Maximum step must be finite and greater than zero.");
            }

            _maxDeltaSeconds = value;
        }
    }




    public FrameTime Advance(TimeSpan elapsed)
    {
        float rawDeltaSeconds = MathF.Max(0f, (float)elapsed.TotalSeconds);
        float unscaledDeltaSeconds = MathF.Min(rawDeltaSeconds, MaxDeltaSeconds);
        float deltaSeconds = IsPaused
            ? 0f
            : MathF.Min(unscaledDeltaSeconds * TimeScale, MaxDeltaSeconds);

        Tick++;

        return new FrameTime(
            rawDeltaSeconds,
            unscaledDeltaSeconds,
            deltaSeconds,
            Tick);
    }
}