using System;

namespace Core2D.Core.Timing;

public sealed class GameTimer
{
    private readonly Func<bool>? _isOwnerAlive;
    private double _elapsedSeconds;
    private long _stateVersion;
    private bool _isAdvancing;

    internal bool IsOwnedByCollection { get; set; }
    public float IntervalSeconds { get; }
    public bool Repeats { get; }
    public int MaxFiresPerUpdate { get; }
    public bool IsRunning { get; private set; }
    public bool IsCancelled { get; private set; }

    public float RemainingSeconds =>
        (float)Math.Max(0d, IntervalSeconds - _elapsedSeconds);

    public event Action<TimerTick>? Fired;



    public GameTimer(float intervalSeconds, bool repeats = false,
        int maxFiresPerUpdate = 1, Func<bool>? isOwnerAlive = null)
    {
        if (!float.IsFinite(intervalSeconds) || intervalSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(intervalSeconds), intervalSeconds,
                "The interval must be finite and greater than zero.");
        }

        if (maxFiresPerUpdate < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxFiresPerUpdate), maxFiresPerUpdate,
                "The firing limit must be at least one.");
        }

        IntervalSeconds = intervalSeconds;
        Repeats = repeats;
        MaxFiresPerUpdate = maxFiresPerUpdate;
        _isOwnerAlive = isOwnerAlive;
    }



    public bool Start()
    {
        if (IsCancelled)
        {
            return false;
        }

        _elapsedSeconds = 0d;
        IsRunning = true;
        _stateVersion++;
        return true;
    }

    public void Stop()
    {
        _elapsedSeconds = 0d;
        IsRunning = false;
        _stateVersion++;
    }

    public void Cancel()
    {
        IsCancelled = true;
        Stop();
    }

    public void Advance(float deltaSeconds)
    {
        if (IsCancelled || _isAdvancing)
        {
            return;
        }

        _isAdvancing = true;

        try
        {
            if (CancelIfOwnerIsGone() || !IsRunning ||
                !float.IsFinite(deltaSeconds) || deltaSeconds <= 0f)
            {
                return;
            }

            _elapsedSeconds += deltaSeconds;

            for (int fireIndex = 0;
                fireIndex < MaxFiresPerUpdate && _elapsedSeconds >= IntervalSeconds;
                fireIndex++)
            {
                _elapsedSeconds -= IntervalSeconds;
                var tick = new TimerTick((float)_elapsedSeconds, fireIndex);

                if (!Repeats)
                {
                    Stop();
                }

                // A callback can restart the timer and leave IsRunning true.
                long versionBeforeCallback = _stateVersion;
                Fired?.Invoke(tick);

                if (CancelIfOwnerIsGone() ||
                    _stateVersion != versionBeforeCallback ||
                    !IsRunning)
                {
                    return;
                }
            }
        }
        finally
        {
            if (Repeats && IsRunning)
            {
                _elapsedSeconds = Math.Min(_elapsedSeconds, IntervalSeconds);
            }

            _isAdvancing = false;
        }
    }

    private bool CancelIfOwnerIsGone()
    {
        if (_isOwnerAlive is null || _isOwnerAlive())
        {
            return false;
        }

        Cancel();
        return true;
    }
}