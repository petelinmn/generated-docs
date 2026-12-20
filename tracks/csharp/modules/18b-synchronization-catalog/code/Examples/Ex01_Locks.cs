// Example: mutual exclusion — lock, System.Threading.Lock, Monitor.TryEnter.
// Module: csharp/18b-synchronization-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Locks"
namespace Examples;

#region account
// The lock guards an invariant: balance never goes below zero, even with many threads.
public sealed class Account(decimal balance)
{
    private readonly Lock _lock = new(); // .NET 9+: a dedicated lock type, faster than lock(object)
    private decimal _balance = balance;

    public decimal Balance
    {
        get { lock (_lock) return _balance; }
    }

    public bool TryWithdraw(decimal amount)
    {
        lock (_lock)
        {
            if (_balance < amount) return false; // check and act under the same lock
            _balance -= amount;
            return true;
        }
    }

    public void Deposit(decimal amount)
    {
        lock (_lock) _balance += amount;
    }
}
#endregion

public static class Locks
{
    #region scope
    // EnterScope returns a ref struct; `using` releases the lock even on exceptions.
    public static int Reentrant()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        using (gate.EnterScope()) // Lock is reentrant for the owning thread
            return gate.IsHeldByCurrentThread ? 2 : 0;
    }
    #endregion

    #region try-enter
    // TryEnter with a timeout: give up instead of waiting forever.
    public static bool TryWhileHeldElsewhere(TimeSpan timeout)
    {
        var gate = new Lock();
        using var held = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var owner = new Thread(() =>
        {
            using (gate.EnterScope())
            {
                held.Set();
                release.Wait();
            }
        });
        owner.Start();
        held.Wait();
        var acquired = gate.TryEnter(timeout);
        if (acquired) gate.Exit();
        release.Set();
        owner.Join();
        return acquired;
    }
    #endregion

    #region monitor
    // The classic pattern the compiler generates for lock(object).
    public static int MonitorPattern(object gate, Func<int> body)
    {
        var lockTaken = false;
        try
        {
            Monitor.Enter(gate, ref lockTaken);
            return body();
        }
        finally
        {
            if (lockTaken) Monitor.Exit(gate);
        }
    }
    #endregion
}
