// Example: Monitor.Wait / Monitor.PulseAll — a condition variable.
// Module: csharp/18b-synchronization-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Latch"
namespace Examples;

#region latch
// A one-shot gate: threads wait until Open() is called. Wait() re-checks the condition in a loop,
// because a waiter may wake up spuriously or after another thread changed the state.
public sealed class Latch
{
    private readonly object _gate = new();
    private bool _open;

    public void Open()
    {
        lock (_gate)
        {
            _open = true;
            Monitor.PulseAll(_gate); // wake every waiter; they re-acquire the lock one by one
        }
    }

    public bool Wait(TimeSpan timeout)
    {
        lock (_gate)
        {
            var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
            while (!_open)
            {
                var left = deadline - Environment.TickCount64;
                if (left <= 0 || !Monitor.Wait(_gate, (int)left)) return _open;
            }
            return true;
        }
    }
}
#endregion

public static class MonitorDemo
{
    #region lost-pulse
    // A Pulse with no waiter is lost: Monitor has no memory, unlike an event or a semaphore.
    public static bool PulseBeforeWait()
    {
        var gate = new object();
        lock (gate) Monitor.Pulse(gate);
        lock (gate) return Monitor.Wait(gate, 50); // false: nobody pulses again
    }
    #endregion
}
