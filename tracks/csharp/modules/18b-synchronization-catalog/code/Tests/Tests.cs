using System.Collections.Immutable;
using Examples;
using Solutions;

namespace Tests;

public class LocksTests
{
    [Fact]
    public void Account_never_goes_negative()
    {
        var account = new Account(1000m);
        var succeeded = 0;
        Parallel.For(0, 2000, _ => { if (account.TryWithdraw(1m)) Interlocked.Increment(ref succeeded); });
        Assert.Equal(1000, succeeded);
        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    public void Lock_is_reentrant() => Assert.Equal(2, Locks.Reentrant());

    [Fact]
    public void TryEnter_times_out() => Assert.False(Locks.TryWhileHeldElsewhere(TimeSpan.FromMilliseconds(50)));

    [Fact]
    public void Monitor_pattern_returns_body_result() => Assert.Equal(7, Locks.MonitorPattern(new object(), () => 7));
}

public class LatchTests
{
    [Fact]
    public void Waiters_pass_after_open()
    {
        var latch = new Latch();
        var waiters = Enumerable.Range(0, 4).Select(_ => Task.Run(() => latch.Wait(TimeSpan.FromSeconds(5)))).ToArray();
        latch.Open();
        Assert.All(Task.WhenAll(waiters).GetAwaiter().GetResult(), Assert.True);
    }

    [Fact]
    public void Closed_latch_times_out() => Assert.False(new Latch().Wait(TimeSpan.FromMilliseconds(30)));

    [Fact]
    public void Pulse_without_waiter_is_lost() => Assert.False(MonitorDemo.PulseBeforeWait());
}

public class AtomicsTests
{
    [Fact]
    public void Interlocked_counts_every_increment()
    {
        var (_, interlocked) = Atomics.Count(4, 100_000);
        Assert.Equal(400_000, interlocked);
    }

    [Fact]
    public void Atomic_max_under_contention()
    {
        var max = 0;
        Parallel.For(0, 10_000, i => Atomics.AtomicMax(ref max, i));
        Assert.Equal(9_999, max);
    }

    [Fact]
    public void Or_returns_previous_value()
    {
        var flags = 0b0001;
        Assert.Equal((0b0001, 0b0101), Atomics.SetFlag(ref flags, 0b0100));
    }

    [Fact]
    public void Publication_is_visible_after_flag()
    {
        var p = new Publication();
        Assert.Null(p.TryRead());
        p.Publish([1, 2, 3]);
        Assert.Equal([1, 2, 3], p.TryRead()!);
    }
}

public class SpinningTests
{
    [Fact]
    public void SpinLock_protects_counter() => Assert.Equal(400_000, Spinning.SumInParallel(4, 100_000));

    [Fact]
    public void Readonly_spinlock_breaks() =>
        Assert.Equal("The calling thread does not hold the lock.", Spinning.ReadonlyField());

    [Fact]
    public void SpinUntil_sees_flag()
    {
        var flag = false;
        _ = Task.Run(async () => { await Task.Delay(20); Volatile.Write(ref flag, true); });
        Assert.True(Spinning.WaitForFlag(() => Volatile.Read(ref flag), TimeSpan.FromSeconds(5)));
    }
}

public class SemaphoresTests
{
    [Fact]
    public async Task Throttle_never_exceeds_limit() => Assert.InRange(await Semaphores.PeakConcurrency(30, 3), 1, 3);

    [Fact]
    public async Task Async_mutex_keeps_all_lines()
    {
        var log = new List<string>();
        await Task.WhenAll(Enumerable.Range(0, 50).Select(i => Semaphores.AppendAsync(log, $"line {i}")));
        Assert.Equal(50, log.Count);
    }

    [Fact]
    public void Named_semaphore_is_shared()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Named semaphores are supported on Windows only.");
        Assert.Equal((true, true, false), Semaphores.NamedSlots($"learn-18b-{Environment.ProcessId}"));
    }
}

public class ReaderWriterTests
{
    [Fact]
    public void Cache_loads_each_key_once()
    {
        var cache = new ReadMostlyCache<int, string>(k => $"v{k}");
        Parallel.For(0, 1000, i => Assert.Equal($"v{i % 10}", cache.Get(i % 10)));
        Assert.Equal(10, cache.Loads);
    }

    [Fact]
    public async Task Scheduler_pair_runs_readers_together_and_writer_alone()
    {
        var (peak, duringWrite) = await ReaderWriterAsync.Run();
        Assert.Equal(3, peak);
        Assert.Equal(0, duringWrite);
    }
}

public class EventsTests
{
    [Fact]
    public void Manual_event_releases_all() => Assert.Equal(5, Events.StartTogether(5));

    [Fact]
    public void Auto_event_does_not_count() => Assert.Equal((true, false), Events.AutoDoesNotCount());

    [Fact]
    public void Countdown_waits_for_all() => Assert.Equal([0, 1, 4, 9], Events.FanOut(4));

    [Fact]
    public void Barrier_runs_post_phase_action_once_per_phase() =>
        Assert.Equal(["phase 0 done", "phase 1 done", "phase 2 done"], Events.Phases(3, 3));
}

public class MutexDemoTests
{
    [Fact]
    public void Second_mutex_opens_existing()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows() || OperatingSystem.IsLinux() || OperatingSystem.IsMacOS(), "Named mutexes need an OS.");
        Assert.Equal((true, false), MutexDemo.SingleInstance($"learn-18b-mutex-{Environment.ProcessId}"));
    }

    [Fact]
    public void Abandoned_mutex_is_reported() => Assert.Equal("abandoned", MutexDemo.Abandoned());

    [Fact]
    public void Only_owner_releases() => Assert.Equal("ApplicationException", MutexDemo.ReleaseFromOtherThread());
}

public class AsyncCoordinationTests
{
    [Fact]
    public void Tcs_continuation_placement()
    {
        Assert.True(AsyncCoordination.ContinuationRunsOnSetter(TaskCreationOptions.None));
        Assert.False(AsyncCoordination.ContinuationRunsOnSetter(TaskCreationOptions.RunContinuationsAsynchronously));
    }

    [Fact]
    public async Task Bounded_channel_delivers_everything() =>
        Assert.Equal(5050, await AsyncCoordination.SumThroughChannel(100, 4));

    [Fact]
    public async Task Cancel_reaches_every_worker() => Assert.Equal(6, await AsyncCoordination.StopWorkers(6));
}

public class ThreadDataTests
{
    [Fact]
    public void Thread_local_slots_add_up() => Assert.Equal((40_000, 4), ThreadData.LocalCounters(4, 10_000));

    [Fact]
    public void Thread_static_initializer_runs_on_one_thread() =>
        Assert.Equal((42, 0), ThreadData.ThreadStaticInitializer());

    [Fact]
    public async Task Async_local_flows_down_not_up() => Assert.Equal(("outer", "outer"), await ThreadData.FlowDown());
}

public class LazyInitTests
{
    [Fact]
    public void Factory_runs_per_mode()
    {
        Assert.Equal(1, LazyInit.FactoryRuns(LazyThreadSafetyMode.ExecutionAndPublication, 8));
        Assert.Equal(8, LazyInit.FactoryRuns(LazyThreadSafetyMode.PublicationOnly, 8));
    }

    [Fact]
    public void Exception_is_cached() => Assert.Equal(("attempt 1", "attempt 1"), LazyInit.CachedFailure());

    [Fact]
    public void Initializer_builds_once() => Assert.Equal(2, LazyInit.TableSize());
}

// Implementation details of .NET 11 read by reflection; they may change in another runtime version.
public class SyncInternalsTests
{
    [Fact]
    public void Kernel_handles_are_lazy()
    {
        Assert.Equal((false, true), SyncInternals.SemaphoreWaitHandleIsLazy());
        Assert.Equal((false, true), SyncInternals.EventWaitHandleIsLazy());
    }

    [Fact]
    public void Building_blocks() => Assert.Equal(
        ["ManualResetEventSlim.m_lock: Lock", "CountdownEvent._event: ManualResetEventSlim", "Barrier._oddEvent: ManualResetEventSlim",
         "SpinLock._owner: Int32", "Mutex handle: SafeWaitHandle"],
        SyncInternals.BuildingBlocks());

    [Fact]
    public void Lock_tracks_owner_and_recursion() =>
        Assert.Equal((Environment.CurrentManagedThreadId, 1u), SyncInternals.LockState());

    [Fact]
    public void Spin_count() => Assert.Equal(Environment.ProcessorCount > 1 ? 35 : 1, SyncInternals.DefaultSpinCount());
}

public class SolutionTests
{
    [Fact]
    public void Solution_once()
    {
        var guard = new OnceGuard();
        var runs = 0;
        var winners = 0;
        Parallel.For(0, 64, _ => { if (guard.TryRun(() => Interlocked.Increment(ref runs))) Interlocked.Increment(ref winners); });
        Assert.Equal((1, 1), (runs, winners));
    }

    [Fact]
    public void Solution_ping_pong() =>
        Assert.Equal(["ping", "pong", "ping", "pong", "ping", "pong"], PingPong.Play(3));

    [Fact]
    public async Task Solution_async_event()
    {
        var e = new AsyncManualResetEvent();
        var waiting = e.WaitAsync();
        Assert.False(waiting.IsCompleted);
        e.Set();
        await waiting.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(e.WaitAsync().IsCompleted); // stays set
        e.Reset();
        Assert.False(e.IsSet);
        using var cts = new CancellationTokenSource(20);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => e.WaitAsync(cts.Token));
    }

    [Fact]
    public void Solution_transfer_without_deadlock()
    {
        var a = new BankAccount(1, 1000m);
        var b = new BankAccount(2, 1000m);
        var forth = Task.Run(() => { for (var i = 0; i < 20_000; i++) Bank.Transfer(a, b, 1m); });
        var back = Task.Run(() => { for (var i = 0; i < 20_000; i++) Bank.Transfer(b, a, 1m); });
        Assert.True(Task.WaitAll([forth, back], TimeSpan.FromSeconds(10)), "deadlock");
        Assert.Equal(2000m, a.Balance + b.Balance);
        Assert.False(Bank.Transfer(a, b, 5000m));
    }

    [Fact]
    public void Solution_atomic_ref()
    {
        var holder = new AtomicRef<ImmutableList<int>>(ImmutableList<int>.Empty);
        Parallel.For(0, 1000, i => holder.Update(list => list.Add(i)));
        Assert.Equal(1000, holder.Value.Count);
        Assert.Equal(Enumerable.Range(0, 1000), holder.Value.Sort());
    }

    [Fact]
    public async Task Solution_async_barrier()
    {
        const int participants = 3, phases = 4;
        var barrier = new AsyncBarrier(participants);
        var progress = new int[participants];
        var maxGap = 0;

        async Task Worker(int me)
        {
            for (var p = 0; p < phases; p++)
            {
                Volatile.Write(ref progress[me], p);
                var gap = Enumerable.Range(0, participants).Max(i => Math.Abs(Volatile.Read(ref progress[i]) - p));
                Examples.Atomics.AtomicMax(ref maxGap, gap);
                await Task.Delay(me * 3);
                await barrier.SignalAndWaitAsync();
            }
        }

        await Task.WhenAll(Enumerable.Range(0, participants).Select(Worker)).WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(maxGap <= 1, $"a worker ran {maxGap} phases ahead");
    }
}
