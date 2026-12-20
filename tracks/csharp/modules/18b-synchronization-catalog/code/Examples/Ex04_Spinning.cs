// Example: SpinLock and SpinWait — busy waiting for very short critical sections.
// Module: csharp/18b-synchronization-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Spinning"
namespace Examples;

public static class Spinning
{
    #region spinlock
    // SpinLock is a mutable struct: keep it in a non-readonly field and pass it by ref.
    private static SpinLock s_lock = new(enableThreadOwnerTracking: false);
    private static long s_total;

    public static long SumInParallel(int threads, int perThread)
    {
        s_total = 0;
        var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
        {
            for (var i = 0; i < perThread; i++)
            {
                var taken = false;
                try
                {
                    s_lock.Enter(ref taken);
                    s_total++;
                }
                finally
                {
                    if (taken) s_lock.Exit(useMemoryBarrier: false);
                }
            }
        })).ToList();
        workers.ForEach(t => t.Start());
        workers.ForEach(t => t.Join());
        return s_total;
    }
    #endregion

    #region readonly-copy
    // A readonly field makes every call work on a defensive copy: Exit sees an unlocked copy.
    private static readonly SpinLock s_broken = new(enableThreadOwnerTracking: true);

    public static string ReadonlyField()
    {
        var taken = false;
        s_broken.Enter(ref taken);
        try
        {
            s_broken.Exit();
            return "exited";
        }
        catch (SynchronizationLockException e)
        {
            return e.Message;
        }
    }
    #endregion

    #region spinwait
    // SpinWait.SpinUntil spins, then yields, then sleeps: a cheap wait for a condition that is about to become true.
    public static bool WaitForFlag(Func<bool> condition, TimeSpan timeout) =>
        SpinWait.SpinUntil(condition, timeout);
    #endregion
}
