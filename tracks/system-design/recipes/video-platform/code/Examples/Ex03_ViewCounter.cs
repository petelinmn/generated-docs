// Example: count views in memory and write them to storage in batches.
//
// Module: system-design/recipes/video-platform (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~ViewCounter"
using System.Collections.Concurrent;

namespace Video.Examples;

#region counter
public sealed class ViewCounter
{
    private ConcurrentDictionary<string, long> _current = new();
    private readonly ReaderWriterLockSlim _swap = new();

    public void View(string videoId)
    {
        _swap.EnterReadLock();                 // many writers at once
        try { _current.AddOrUpdate(videoId, 1, (_, n) => n + 1); }
        finally { _swap.ExitReadLock(); }
    }

    // One write per video per interval instead of one per view.
    // The price: counts still in memory are lost if the process dies.
    public IReadOnlyDictionary<string, long> Drain()
    {
        _swap.EnterWriteLock();
        try
        {
            var batch = _current;
            _current = new();
            return batch;
        }
        finally { _swap.ExitWriteLock(); }
    }
}
#endregion
