// Example: task types — ready-made tasks, statuses, ValueTask on the synchronous path.
// Module: csharp/10a-async-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~TaskTypes"
using System.Collections.Concurrent;

namespace Examples;

public static class TaskTypes
{
    #region ready-made
    public static TaskStatus[] ReadyMade() => [
        Task.CompletedTask.Status,
        Task.FromResult(42).Status,
        Task.FromException(new InvalidOperationException()).Status,
        Task.FromCanceled(new CancellationToken(canceled: true)).Status];
    #endregion

    #region lifecycle
    public static async Task<TaskStatus[]> Lifecycle()
    {
        var gate = new TaskCompletionSource();
        Task running = Task.Run(async () => await gate.Task);
        TaskStatus before = running.Status;    // WaitingForActivation or Running
        gate.SetResult();
        await running;
        Task cold = new(() => { });            // a cold task: nobody started it
        return [before, running.Status, cold.Status];
    }
    #endregion

    #region valuetask
    private static readonly ConcurrentDictionary<int, string> Cache = new() { [1] = "one" };

    // A cache hit completes synchronously: no Task object is allocated.
    public static ValueTask<string> GetAsync(int id) =>
        Cache.TryGetValue(id, out var hit) ? new ValueTask<string>(hit) : new ValueTask<string>(LoadAsync(id));

    private static async Task<string> LoadAsync(int id)
    {
        await Task.Yield();                    // pretend I/O
        return Cache.GetOrAdd(id, i => $"item{i}");
    }
    #endregion

    #region task-from-result
    public static Task<string> GetAsTask(int id) =>
        Cache.TryGetValue(id, out var hit) ? Task.FromResult(hit) : LoadAsync(id);
    #endregion
}
