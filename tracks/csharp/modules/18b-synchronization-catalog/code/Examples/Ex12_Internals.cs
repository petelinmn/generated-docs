// Example: looking inside synchronization types with reflection (private fields are .NET 11 implementation details).
// Module: csharp/18b-synchronization-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~SyncInternals"
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Examples;

[UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Teaching example over BCL internals.")]
public static class SyncInternals
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    private static object? Field(object target, string name) =>
        target.GetType().GetField(name, Private)?.GetValue(target);

    #region lazy-kernel
    // SemaphoreSlim and ManualResetEventSlim create a kernel event only when someone asks for a WaitHandle.
    public static (bool Before, bool After) SemaphoreWaitHandleIsLazy()
    {
        using var semaphore = new SemaphoreSlim(1);
        var before = Field(semaphore, "m_waitHandle") is not null;
        _ = semaphore.AvailableWaitHandle;
        return (before, Field(semaphore, "m_waitHandle") is not null);
    }

    public static (bool Before, bool After) EventWaitHandleIsLazy()
    {
        using var gate = new ManualResetEventSlim();
        var before = Field(gate, "m_eventObj") is not null;
        _ = gate.WaitHandle;
        return (before, Field(gate, "m_eventObj") is not null);
    }
    #endregion

    #region built-on
    // Higher-level primitives are built from lower-level ones.
    public static IReadOnlyList<string> BuildingBlocks() =>
    [
        $"ManualResetEventSlim.m_lock: {typeof(ManualResetEventSlim).GetField("m_lock", Private)!.FieldType.Name}",
        $"CountdownEvent._event: {typeof(CountdownEvent).GetField("_event", Private)!.FieldType.Name}",
        $"Barrier._oddEvent: {typeof(Barrier).GetField("_oddEvent", Private)!.FieldType.Name}",
        $"SpinLock._owner: {typeof(SpinLock).GetField("_owner", Private)!.FieldType.Name}",
        $"Mutex handle: {typeof(WaitHandle).GetField("_waitHandle", Private)!.FieldType.Name}",
    ];
    #endregion

    #region lock-state
    // System.Threading.Lock keeps the owner's managed thread id and a recursion count.
    // CS9216 fires on any conversion of a Lock to object, not only inside lock(...): here it is intended.
#pragma warning disable CS9216
    public static (int Owner, uint Recursion) LockState()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        using (gate.EnterScope())
            return ((int)Field(gate, "_owningThreadId")!, (uint)Field(gate, "_recursionCount")!);
    }
#pragma warning restore CS9216
    #endregion

    #region spin-count
    // ManualResetEventSlim spins before blocking: 35 iterations on a multi-core machine, 1 on a single core.
    public static int DefaultSpinCount()
    {
        using var gate = new ManualResetEventSlim();
        return gate.SpinCount;
    }
    #endregion
}
