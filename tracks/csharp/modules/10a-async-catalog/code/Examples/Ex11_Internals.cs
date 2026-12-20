// Example: internals — the compiler-generated state machine, cached tasks, allocation per call.
// Module: csharp/10a-async-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Internals"
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Examples;

public static class AsyncInternals
{
    #region state-machine
    public static async Task<int> TwoAwaits()
    {
        await Task.Yield();
        await Task.Yield();
        return 1;
    }

    // The compiler emits a nested type implementing IAsyncStateMachine.
    public static (bool IsValueType, string[] Fields) StateMachineOf(string method)
    {
        Type sm = typeof(AsyncInternals).GetMethod(method)!.GetCustomAttribute<AsyncStateMachineAttribute>()!.StateMachineType;
        string[] fields = sm.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Select(f => f.Name).Order(StringComparer.Ordinal).ToArray();
        return (sm.IsValueType, fields);
    }
    #endregion

    #region cached-tasks
    // An async method that finishes synchronously returns a cached task for some values.
    public static async Task<int> Sync(int value) { await Task.CompletedTask; return value; }

    public static bool SameTaskTwice(int value) => ReferenceEquals(Sync(value), Sync(value));
    #endregion

    #region allocations
    public static long BytesPerCall(Func<Task> call, int iterations = 1000)
    {
        call().GetAwaiter().GetResult();       // warm up
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < iterations; i++) call().GetAwaiter().GetResult();
        return (GC.GetAllocatedBytesForCurrentThread() - before) / iterations;
    }
    #endregion
}
