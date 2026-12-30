// Example: an async method runs synchronously up to the first incomplete await, then returns to the caller.
// Module: csharp/10-async-await (basics)
// Tests: dotnet test --filter "FullyQualifiedName~AwaitFlow"
namespace Examples;

public static class AwaitFlow
{
    public static async Task<int> GetNumberAsync()
    {
        await Task.Delay(50);      // the thread is free while we wait
        return 42;                 // becomes the Task<int> result
    }

    public static async Task<List<string>> TraceAsync(Task gate)
    {
        var log = new List<string>();

        async Task Inner()
        {
            log.Add("before await");
            await gate;                    // suspends while the gate is closed
            log.Add("after await");
        }

        var task = Inner();
        log.Add("returned to caller");
        await task;
        return log;
    }
}
