using System.Collections.Generic;

namespace Core2D.Core.Collections;

public sealed class Group<T> : ISweepable where T : class
{
    private readonly List<T> _active = new();
    private readonly List<T> _pendingAdds = new();
    private readonly HashSet<int> _removedIndexes = new();

    public int LiveCount => _active.Count - _removedIndexes.Count;
    public int SlotCount => _active.Count;



    public bool QueueAdd(T? item)
    {
        if (item is null ||
            FindIndex(_active, item) >= 0 ||
            FindIndex(_pendingAdds, item) >= 0)
        {
            return false;
        }

        _pendingAdds.Add(item);
        return true;
    }

    public bool Remove(T? item)
    {
        int activeIndex = FindIndex(_active, item);
        if (activeIndex >= 0)
        {
            return _removedIndexes.Add(activeIndex);
        }

        int pendingIndex = FindIndex(_pendingAdds, item);
        if (pendingIndex < 0)
        {
            return false;
        }

        _pendingAdds.RemoveAt(pendingIndex);
        return true;
    }

    public bool IsLive(T? item)
    {
        int index = FindIndex(_active, item);
        
        return index >= 0 && !_removedIndexes.Contains(index);
    }

    public T? GetLiveItemAt(int index)
    {
        if (_removedIndexes.Contains(index))
        {
            return null;
        }

        return _active[index];
    }

    public void Sweep()
    {
        for (int index = _active.Count - 1; index >= 0; index--)
        {
            if (_removedIndexes.Contains(index))
            {
                _active.RemoveAt(index);
            }
        }

        _removedIndexes.Clear();

        _active.AddRange(_pendingAdds);
        _pendingAdds.Clear();
    }

    public void Clear()
    {
        _active.Clear();
        _pendingAdds.Clear();
        _removedIndexes.Clear();
    }

    private static int FindIndex(List<T> items, T? item)
    {
        for (int index = 0; index < items.Count; index++)
        {
            // With the class constraint, == checks for the same instance.
            if (items[index] == item)
            {
                return index;
            }
        }

        return -1;
    }
}