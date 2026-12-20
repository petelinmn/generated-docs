// Example: Interlocked and Volatile — atomic operations and safe publication.
// Module: csharp/18b-synchronization-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Atomics"
namespace Examples;

public static class Atomics
{
    #region counter
    // volatile does not make ++ atomic: read, add and write are three steps.
    private static volatile int s_volatile;
    private static int s_interlocked;

    public static (int Volatile, int Interlocked) Count(int threads, int perThread)
    {
        s_volatile = 0;
        s_interlocked = 0;
        var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
        {
            for (var i = 0; i < perThread; i++)
            {
                s_volatile++;                                // lost updates
                Interlocked.Increment(ref s_interlocked);
            }
        })).ToList();
        workers.ForEach(t => t.Start());
        workers.ForEach(t => t.Join());
        return (s_volatile, s_interlocked);
    }
    #endregion

    #region cas
    // A compare-and-swap loop: any "read, compute, write" can be made atomic this way.
    public static int AtomicMax(ref int target, int value)
    {
        var current = Volatile.Read(ref target);
        while (value > current)
        {
            var seen = Interlocked.CompareExchange(ref target, value, current);
            if (seen == current) return value; // our write won
            current = seen;                    // someone else changed it: retry with the new value
        }
        return current;
    }
    #endregion

    #region flags
    // Interlocked.Or / And (.NET 5+) set and clear bits atomically and return the old value.
    public static (int Before, int After) SetFlag(ref int flags, int flag)
    {
        var before = Interlocked.Or(ref flags, flag);
        return (before, Volatile.Read(ref flags));
    }
    #endregion
}

#region publish
// Safe publication: the writer fills the data, then sets the flag with release semantics;
// the reader checks the flag with acquire semantics and only then reads the data.
public sealed class Publication
{
    private int[] _data = [];
    private bool _ready;

    public void Publish(int[] data)
    {
        _data = data;
        Volatile.Write(ref _ready, true); // earlier writes cannot move after this one
    }

    public int[]? TryRead() =>
        Volatile.Read(ref _ready) ? _data : null; // later reads cannot move before this one
}
#endregion
