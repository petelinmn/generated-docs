// Example: exceptions surface at the await; cancellation is cooperative.
// Module: csharp/10-async-await (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ErrorsAndCancellation"
namespace Examples;

public static class ErrorsAndCancellation
{
    public static async Task Fail() { await Task.Delay(10); throw new InvalidOperationException("boom"); }

    public static async Task Loop(CancellationToken ct)
    {
        while (true)
        {
            ct.ThrowIfCancellationRequested();   // cooperative check
            await Task.Delay(30, ct);            // the delay itself reacts to the token
        }
    }

    public static Task<bool> OnPoolThreadAsync() => Task.Run(() => Thread.CurrentThread.IsThreadPoolThread);
}
