// Example: Mutex belongs to a thread; a named one is visible to other processes.
// Module: csharp/18a-synchronization-primitives (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Mutex"
namespace Examples;

public static class Kernel
{
    #region single
    // Returns false when another owner (for example another process) already holds the name.
    public static bool TryRunExclusively(string name, Action action)
    {
        using var mutex = new Mutex(initiallyOwned: false, name);
        bool owned;
        try
        {
            owned = mutex.WaitOne(TimeSpan.Zero);
        }
        catch (AbandonedMutexException)
        {
            owned = true;   // the previous owner died while holding it; we own it now
        }
        if (!owned) return false;
        try
        {
            action();
            return true;
        }
        finally
        {
            mutex.ReleaseMutex();   // on the same thread that acquired it
        }
    }
    #endregion
}
