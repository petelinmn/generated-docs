using Examples;
using Solutions;

namespace Tests;

file static class T
{
    public static CancellationToken Token => TestContext.Current.CancellationToken;
    public static readonly TimeSpan Long = TimeSpan.FromSeconds(10);
}

public class GateTests
{
    [Fact]
    public async Task A_busy_gate_times_out_and_stays_consistent()
    {
        using var gate = new Gate(1);
        var release = new TaskCompletionSource();
        var first = gate.TryRunAsync(() => release.Task, T.Long, T.Token);

        Assert.Equal(0, gate.Free);
        Assert.False(await gate.TryRunAsync(() => Task.CompletedTask, TimeSpan.Zero, T.Token));

        release.SetResult();
        Assert.True(await first);
        Assert.Equal(1, gate.Free);
    }

    [Fact]
    public async Task An_exception_does_not_lose_the_permit()
    {
        using var gate = new Gate(1);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            gate.TryRunAsync(() => throw new InvalidOperationException(), T.Long, T.Token));

        Assert.Equal(1, gate.Free);
    }

    [Fact]
    public async Task A_cancelled_wait_takes_no_permit()
    {
        using var semaphore = new SemaphoreSlim(0);
        using var source = new CancellationTokenSource();
        var waiting = semaphore.WaitAsync(source.Token);

        source.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
        semaphore.Release();
        Assert.Equal(1, semaphore.CurrentCount);
    }

    [Fact]
    public async Task Results_keep_the_input_order()
    {
        var results = await Throttled.SelectAsync([30, 1, 10], 2,
            async (ms, token) => { await Task.Delay(ms, token); return ms; }, T.Token);

        Assert.Equal([30, 1, 10], results);
    }
}

public class SemaphoreFactsTests
{
    [Fact]
    public void Releasing_too_often_throws_when_a_maximum_is_set()
    {
        using var limited = new SemaphoreSlim(1, 1);
        Assert.Throws<SemaphoreFullException>(() => limited.Release());

        using var unlimited = new SemaphoreSlim(1);
        unlimited.Release();                          // silently grows
        Assert.Equal(2, unlimited.CurrentCount);
    }

    [Fact]
    public void It_is_not_reentrant()
    {
        using var semaphore = new SemaphoreSlim(1, 1);

        Assert.True(semaphore.Wait(0, T.Token));
        Assert.False(semaphore.Wait(0, T.Token));
        semaphore.Release();
    }

    [Fact]
    public void The_Lock_type_is_reentrant()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        {
            Assert.True(gate.TryEnter());
            Assert.True(gate.IsHeldByCurrentThread);
            gate.Exit();
        }
        Assert.False(gate.IsHeldByCurrentThread);
    }
}

public class LockTests
{
    [Fact]
    public async Task AsyncLock_lets_one_at_a_time_and_ignores_a_double_dispose()
    {
        var asyncLock = new AsyncLock();
        var total = 0;

        await Task.WhenAll(Enumerable.Range(0, 100).Select(async _ =>
        {
            using (await asyncLock.LockAsync(T.Token))
            {
                var seen = total;
                await Task.Yield();
                total = seen + 1;
            }
        }));
        var releaser = await asyncLock.LockAsync(T.Token);
        releaser.Dispose();
        releaser.Dispose();

        Assert.Equal(100, total);
    }

    [Fact]
    public async Task Keyed_lock_serializes_one_key_and_frees_entries()
    {
        var keyed = new KeyedLock<string>();
        var blockA = new TaskCompletionSource<int>();
        var first = keyed.RunAsync("a", () => blockA.Task, T.Token);
        var sameKey = keyed.RunAsync("a", () => Task.FromResult(2), T.Token);
        var otherKey = keyed.RunAsync("b", () => Task.FromResult(3), T.Token);

        Assert.Equal(3, await otherKey);
        Assert.False(sameKey.IsCompleted);
        blockA.SetResult(1);

        int[] results = [await first, await sameKey];
        Assert.Equal(new[] { 1, 2 }, results);
        Assert.Equal(0, keyed.Count);
    }
}

public class LazyTests
{
    [Fact]
    public async Task The_factory_runs_once_for_many_callers()
    {
        var calls = 0;
        var lazy = new AsyncLazy<int>(async () => { Interlocked.Increment(ref calls); await Task.Delay(20); return 7; });

        var values = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => lazy.Value));

        Assert.All(values, v => Assert.Equal(7, v));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task A_failure_is_not_cached_but_Lazy_of_task_caches_it()
    {
        var calls = 0;
        Task<int> Flaky() => ++calls == 1 ? Task.FromException<int>(new IOException()) : Task.FromResult(1);

        var retrying = new AsyncLazy<int>(Flaky);
        await Assert.ThrowsAsync<IOException>(() => retrying.Value);
        Assert.Equal(1, await retrying.Value);

        calls = 0;
        var caching = new Lazy<Task<int>>(Flaky);
        await Assert.ThrowsAsync<IOException>(() => caching.Value);
        await Assert.ThrowsAsync<IOException>(() => caching.Value);
        Assert.Equal(1, calls);
    }
}

public class SignalTests
{
    [Fact]
    public async Task Async_event_releases_all_waiters_until_reset()
    {
        var signal = new AsyncManualResetEvent();
        var first = signal.WaitAsync(T.Token);
        var second = signal.WaitAsync(T.Token);

        Assert.False(first.IsCompleted);
        signal.Set();
        await Task.WhenAll(first, second);
        Assert.True(signal.WaitAsync(T.Token).IsCompletedSuccessfully);

        signal.Reset();
        Assert.False(signal.WaitAsync(T.Token).IsCompleted);
    }

    [Fact]
    public void Manual_reset_stays_set_and_auto_reset_consumes_the_signal()
    {
        using var manual = new ManualResetEventSlim(true);
        Assert.True(manual.Wait(0, T.Token));
        Assert.True(manual.Wait(0, T.Token));

        using var auto = new AutoResetEvent(true);
        Assert.True(auto.WaitOne(0));
        Assert.False(auto.WaitOne(0));
    }

    [Fact]
    public void Countdown_waits_for_every_worker() => Assert.Equal(8, Signals.Countdown(8));

    [Fact]
    public void Barrier_runs_the_action_once_per_phase() =>
        Assert.Equal(["phase 0 done", "phase 1 done", "phase 2 done"], Signals.Phases(4, 3));
}

public class MutexTests
{
    [Fact]
    public void Only_one_owner_of_a_name()
    {
        var name = $"learn-{Guid.NewGuid():N}";
        var secondRan = true;

        var firstRan = Kernel.TryRunExclusively(name, () =>
        {
            var other = new Thread(() => secondRan = Kernel.TryRunExclusively(name, () => { }));
            other.Start();
            other.Join();
        });

        Assert.True(firstRan);
        Assert.False(secondRan);
    }

    [Fact]
    public void Another_thread_cannot_release_a_mutex()
    {
        using var mutex = new Mutex(initiallyOwned: true);
        Exception? error = null;
        var other = new Thread(() => error = Record.Exception(mutex.ReleaseMutex));
        other.Start();
        other.Join();
        mutex.ReleaseMutex();

        Assert.IsType<ApplicationException>(error);
    }

    [Fact]
    public void An_abandoned_mutex_is_reported_to_the_next_owner()
    {
        using var mutex = new Mutex();
        var owner = new Thread(() => mutex.WaitOne());   // ends without releasing
        owner.Start();
        owner.Join();

        Assert.Throws<AbandonedMutexException>(() => mutex.WaitOne(T.Long));
        mutex.ReleaseMutex();                            // we own it despite the exception
    }
}

public class RegistryTests
{
    [Fact]
    public async Task Concurrent_callers_get_one_id_per_name()
    {
        using var registry = new Registry();

        var ids = await Task.WhenAll(Enumerable.Range(0, 200)
            .Select(i => Task.Run(() => registry.GetOrAdd($"n{i % 5}"), T.Token)));

        Assert.Equal(5, registry.Count);
        Assert.Equal(5, ids.Distinct().Count());
    }

    [Fact]
    public void Recursion_is_not_allowed_by_default()
    {
        using var rw = new ReaderWriterLockSlim();
        rw.EnterReadLock();
        try
        {
            Assert.Throws<LockRecursionException>(rw.EnterReadLock);
            Assert.Throws<LockRecursionException>(rw.EnterWriteLock);   // a read cannot be upgraded
        }
        finally { rw.ExitReadLock(); }
    }
}

public class LimiterTests
{
    [Fact]
    public async Task Excess_beyond_the_queue_is_refused()
    {
        await using var limiter = Limiters.Create(permits: 1, queue: 1);
        var release = new TaskCompletionSource();

        var running = Limiters.TryRunAsync(limiter, () => release.Task, T.Token);
        var queued = Limiters.TryRunAsync(limiter, () => Task.CompletedTask, T.Token);
        var refused = await Limiters.TryRunAsync(limiter, () => Task.CompletedTask, T.Token);

        Assert.False(refused);
        Assert.False(queued.IsCompleted);
        release.SetResult();
        Assert.True(await running);
        Assert.True(await queued);
    }
}

public class SolutionTests
{
    [Fact]
    public async Task Peak_equals_the_limit() => Assert.Equal(3, await Exercises.PeakAsync(12, 3));

    [Fact]
    public async Task Bounded_buffer_blocks_the_producer()
    {
        var buffer = new BoundedBuffer<int>(1);
        await buffer.AddAsync(1, T.Token);
        var second = buffer.AddAsync(2, T.Token);

        Assert.False(second.IsCompleted);
        Assert.Equal(1, await buffer.TakeAsync(T.Token));
        await second;
        Assert.Equal(2, await buffer.TakeAsync(T.Token));
    }

    [Fact]
    public async Task Once_runs_once()
    {
        var once = new Once();
        var runs = 0;

        await Task.WhenAll(Enumerable.Range(0, 100)
            .Select(_ => Task.Run(() => once.Run(() => Interlocked.Increment(ref runs)), T.Token)));

        Assert.Equal(1, runs);
    }
}

// Facts quoted in the "gotchas" and "reference" sections of the expert level.
public class ReferenceFactsTests
{
    [Fact]
    public void Release_returns_the_previous_count()
    {
        using var semaphore = new SemaphoreSlim(0, 5);
        Assert.Equal(0, semaphore.Release(3));
        Assert.Equal(3, semaphore.CurrentCount);
    }

    [Fact]
    public void Lock_cast_to_object_is_a_different_lock()
    {
        var gate = new Lock();
#pragma warning disable CS9216
        object boxed = gate;
        lock (boxed) Assert.False(gate.IsHeldByCurrentThread);
#pragma warning restore CS9216
    }

    [Fact]
    public void Misuse_throws()
    {
        using var countdown = new CountdownEvent(1);
        countdown.Signal();
        Assert.Throws<InvalidOperationException>(() => countdown.Signal());
        Assert.Throws<SynchronizationLockException>(() => Monitor.Exit(new object()));
    }

    [Fact]
    public void WaitAny_returns_the_index_of_the_signalled_handle()
    {
        using var first = new ManualResetEvent(false);
        using var second = new ManualResetEvent(true);
        Assert.Equal(1, WaitHandle.WaitAny([first, second], 0));
    }
}

public class OtherTests
{
    [Fact]
    public async Task SpinLock_protects_a_counter()
    {
        var counter = new SpinCounter();
        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(
            () => { for (var i = 0; i < 1000; i++) counter.Increment(); }, T.Token)));

        Assert.Equal(4000, counter.Value);
    }

    [Fact]
    public void Spin_wait_returns_once_the_flag_is_set()
    {
        var flag = 0;
        var setter = new Thread(() => Volatile.Write(ref flag, 1));
        setter.Start();
        SpinCounter.Until(ref flag);
        setter.Join();

        Assert.Equal(1, flag);
    }

    [Fact]
    public void SpinLock_with_owner_tracking_rejects_reentry()
    {
        var spin = new SpinLock(enableThreadOwnerTracking: true);
        var first = false;
        spin.Enter(ref first);

        Assert.Throws<LockRecursionException>(() => { var second = false; spin.Enter(ref second); });
        spin.Exit();
    }

    [Fact]
    public void SpinLock_without_tracking_cannot_be_taken_twice()
    {
        var spin = new SpinLock(enableThreadOwnerTracking: false);
        bool first = false, second = false;
        spin.Enter(ref first);

        spin.TryEnter(10, ref second);   // a plain Enter would spin for ever here
        Assert.False(second);
        spin.Exit();
    }

    [Fact]
    public void Compare_and_swap_keeps_the_maximum()
    {
        var max = 0;
        Parallel.For(1, 1001, i => Atomic.Max(ref max, i));

        Assert.Equal(1000, max);
    }

    [Fact]
    public void LazyInitializer_publishes_one_instance()
    {
        var cache = new Cache();
        Assert.Same(cache.Map, cache.Map);
    }

    [Fact]
    public void Per_thread_values_add_up() => Assert.Equal(5050, PerThread.Sum([.. Enumerable.Range(1, 100)]));

    [Fact]
    public void Blocking_queue_delivers_everything() => Assert.Equal(55, Pipeline.Run(10, 2));

    [Fact]
    public async Task Bounded_loop_processes_all_items() =>
        Assert.Equal(55, await Bounded.SumAsync(Enumerable.Range(1, 10), 3, T.Token));
}
