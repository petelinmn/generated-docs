// Example: Mutex — a kernel lock with an owner thread, visible across processes when named.
// Module: csharp/18b-synchronization-catalog (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~MutexDemo"
namespace Examples;

public static class MutexDemo
{
    #region single-instance
    // The classic "only one copy of the app" check. createdNew is false if the name already exists.
    public static (bool FirstCreated, bool SecondCreated) SingleInstance(string name)
    {
        using var first = new Mutex(initiallyOwned: false, name, out var firstCreated);
        using var second = new Mutex(initiallyOwned: false, name, out var secondCreated);
        return (firstCreated, secondCreated);
    }
    #endregion

    #region abandoned
    // A thread that exits while owning a mutex abandons it: the next waiter gets the mutex
    // together with AbandonedMutexException — a signal that the protected state may be broken.
    public static string Abandoned()
    {
        using var mutex = new Mutex();
        var owner = new Thread(() => mutex.WaitOne()); // never released
        owner.Start();
        owner.Join();
        try
        {
            mutex.WaitOne();
            return "acquired";
        }
        catch (AbandonedMutexException)
        {
            mutex.ReleaseMutex(); // we own it now
            return "abandoned";
        }
    }
    #endregion

    #region owner
    // Only the owner thread may release a mutex.
    public static string ReleaseFromOtherThread()
    {
        using var mutex = new Mutex();
        mutex.WaitOne();
        string result = "";
        var other = new Thread(() =>
        {
            try { mutex.ReleaseMutex(); result = "released"; }
            catch (ApplicationException e) { result = e.GetType().Name; }
        });
        other.Start();
        other.Join();
        mutex.ReleaseMutex();
        return result;
    }
    #endregion
}
