using System.Collections.Generic;

namespace Core2D.Core.Timing;

public sealed class TimerCollection
{
    private readonly List<GameTimer> _timers = new List<GameTimer>();
    private readonly List<GameTimer> _pendingAdds = new List<GameTimer>();
    private bool _isAdvancing;



    public bool Add(GameTimer? timer)
    {
        if (timer is null || timer.IsCancelled || timer.IsOwnedByCollection)
        {
            return false;
        }

        List<GameTimer> destination = _isAdvancing ? _pendingAdds : _timers;
        destination.Add(timer);
        timer.IsOwnedByCollection = true;
        return true;
    }

    public void Advance(float deltaSeconds)
    {
        if (_isAdvancing)
        {
            return;
        }

        _isAdvancing = true;

        try
        {
            for (int index = 0; index < _timers.Count; index++)
            {
                GameTimer timer = _timers[index];

                if (!timer.IsCancelled)
                {
                    timer.Advance(deltaSeconds);
                }
            }
        }
        finally
        {
            _isAdvancing = false;

            RemoveCancelledTimers(_timers);
            RemoveCancelledTimers(_pendingAdds);

            _timers.AddRange(_pendingAdds);
            _pendingAdds.Clear();
        }
    }

    public void CancelAll()
    {
        CancelTimers(_timers);
        CancelTimers(_pendingAdds);

        if (!_isAdvancing)
        {
            RemoveCancelledTimers(_timers);
            RemoveCancelledTimers(_pendingAdds);
        }
    }

    private static void CancelTimers(List<GameTimer> timers)
    {
        for (int index = 0; index < timers.Count; index++)
        {
            timers[index].Cancel();
        }
    }

    private static void RemoveCancelledTimers(List<GameTimer> timers)
    {
        for (int index = timers.Count - 1; index >= 0; index--)
        {
            GameTimer timer = timers[index];

            if (timer.IsCancelled)
            {
                timer.IsOwnedByCollection = false;
                timers.RemoveAt(index);
            }
        }
    }
}