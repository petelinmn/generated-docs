// Solution: exercise 2 - a reusable debouncer.
// Module: blazor/recipes/data-grid-virtualization (exercises)
namespace Solutions;

public sealed class S02_Debouncer(TimeProvider time, TimeSpan delay) : IDisposable
{
    private CancellationTokenSource? pending;

    public async Task RunAsync(Func<Task> action)
    {
        pending?.Cancel();
        pending = new CancellationTokenSource();
        var token = pending.Token;
        try
        {
            await Task.Delay(delay, time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        await action();
    }

    public void Dispose() => pending?.Cancel();
}
