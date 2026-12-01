// Example: ReaderWriterLockSlim with an upgradeable read - check first, write only if needed.
// Module: csharp/18a-synchronization-primitives (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Registry"
namespace Examples;

#region registry
public sealed class Registry : IDisposable
{
    private readonly ReaderWriterLockSlim _lock = new();
    private readonly Dictionary<string, int> _ids = [];

    public int GetOrAdd(string name)
    {
        _lock.EnterUpgradeableReadLock();     // readers continue; only one upgradeable holder
        try
        {
            if (_ids.TryGetValue(name, out var id)) return id;
            _lock.EnterWriteLock();
            try
            {
                return _ids[name] = _ids.Count + 1;
            }
            finally { _lock.ExitWriteLock(); }
        }
        finally { _lock.ExitUpgradeableReadLock(); }
    }

    public int Count
    {
        get
        {
            _lock.EnterReadLock();
            try { return _ids.Count; }
            finally { _lock.ExitReadLock(); }
        }
    }

    public void Dispose() => _lock.Dispose();
}
#endregion
