// Example: awaitables — the awaiter pattern, IValueTaskSource, pooling method builder.
// Module: csharp/10a-async-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Awaitables"
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Sources;

namespace Examples;

#region awaiter-pattern
// Anything with GetAwaiter() can be awaited — even a TimeSpan.
public static class TimeSpanAwaiterExtensions
{
    public static TaskAwaiter GetAwaiter(this TimeSpan delay) => Task.Delay(delay).GetAwaiter();
}
#endregion

#region value-task-source
// One reusable source: every WaitAsync returns a ValueTask over the same object, so a wait allocates nothing.
public sealed class ReusableSignal : IValueTaskSource
{
    private ManualResetValueTaskSourceCore<bool> _core = new() { RunContinuationsAsynchronously = true };

    public ValueTask WaitAsync() => new(this, _core.Version);

    public void Set() => _core.SetResult(true);

    void IValueTaskSource.GetResult(short token)
    {
        _core.GetResult(token);
        _core.Reset();                         // ready for the next WaitAsync
    }

    ValueTaskSourceStatus IValueTaskSource.GetStatus(short token) => _core.GetStatus(token);

    void IValueTaskSource.OnCompleted(Action<object?> continuation, object? state, short token,
        ValueTaskSourceOnCompletedFlags flags) => _core.OnCompleted(continuation, state, token, flags);
}
#endregion

public static class Awaitables
{
    #region await-timespan
    public static async Task<bool> AwaitTimeSpan()
    {
        await TimeSpan.FromMilliseconds(1);
        return true;
    }
    #endregion

    #region pooling-builder
    // The state machine box is taken from a pool instead of being allocated per call.
    [AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
    public static async ValueTask<int> PooledAsync(int x)
    {
        await Task.Yield();
        return x + 1;
    }

    public static async ValueTask<int> RegularAsync(int x)
    {
        await Task.Yield();
        return x + 1;
    }
    #endregion
}
