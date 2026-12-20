using Examples;
using Microsoft.Extensions.Time.Testing;
using Solutions;

namespace Tests;

internal static class Fake
{
    // Advances fake time in small steps until the task completes (continuations may need a few hops).
    public static async Task<T> Drive<T>(FakeTimeProvider time, Task<T> task, TimeSpan step, int maxSteps = 1000)
    {
        for (int i = 0; i < maxSteps && !task.IsCompleted; i++)
        {
            time.Advance(step);
            await Task.Delay(1);
        }
        return await task.WaitAsync(TimeSpan.FromSeconds(5));
    }
}

public class TaskTypesTests
{
    [Fact]
    public void Ready_made_tasks() => Assert.Equal(
        [TaskStatus.RanToCompletion, TaskStatus.RanToCompletion, TaskStatus.Faulted, TaskStatus.Canceled],
        TaskTypes.ReadyMade());

    [Fact]
    public async Task Lifecycle()
    {
        TaskStatus[] s = await TaskTypes.Lifecycle();
        Assert.Contains(s[0], new[] { TaskStatus.WaitingForActivation, TaskStatus.Running, TaskStatus.WaitingToRun });
        Assert.Equal(TaskStatus.RanToCompletion, s[1]);
        Assert.Equal(TaskStatus.Created, s[2]);
    }

    [Fact]
    public async Task ValueTask_hit_and_miss()
    {
        Assert.Equal("one", await TaskTypes.GetAsync(1));
        Assert.Equal("item2", await TaskTypes.GetAsync(2));
    }

    [Fact]
#pragma warning disable xUnit1031 // blocking on completed tasks on purpose: allocations are per thread
    public void ValueTask_hit_does_not_allocate_but_FromResult_does()
    {
        TaskTypes.GetAsync(1).GetAwaiter().GetResult();
        TaskTypes.GetAsTask(1).GetAwaiter().GetResult();
        long b0 = GC.GetAllocatedBytesForCurrentThread();
        TaskTypes.GetAsync(1).GetAwaiter().GetResult();
        long b1 = GC.GetAllocatedBytesForCurrentThread();
        TaskTypes.GetAsTask(1).GetAwaiter().GetResult();
        long b2 = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(0, b1 - b0);
        Assert.True(b2 - b1 > 0);
    }
#pragma warning restore xUnit1031
}

public class StartingTests
{
    [Fact]
    public async Task Task_run() => Assert.Equal(5050, await Starting.SumAsync(100));

    [Fact]
    public async Task StartNew_with_async_lambda_returns_task_of_task() => Assert.Equal((true, 42), await Starting.StartNewWithAsyncLambda());

    [Fact]
    public async Task Long_running_uses_a_dedicated_thread()
    {
        Assert.True(await Starting.RunsOnPoolThread(TaskCreationOptions.None));
        Assert.False(await Starting.RunsOnPoolThread(TaskCreationOptions.LongRunning));
    }

    [Fact]
    public async Task Yield_returns_to_the_caller() => Assert.Equal((true, false), await Starting.CompletedSynchronously());
}

public class CombinatorsTests
{
    [Fact]
    public async Task When_all_keeps_order() => Assert.Equal(new[] { 10, 20, 30 }, await Combinators.LoadAll([1, 2, 3]));

    [Fact]
    public async Task Await_rethrows_one_exception_task_keeps_all()
    {
        var (caught, all) = await Combinators.WhenAllErrors();
        Assert.Equal("b", caught);            // the first to fail (observed on .NET 11)
        Assert.Equal(["b", "a"], all);
    }

    [Fact]
    public async Task Race_takes_first_and_cancels_loser()
    {
        var loserCanceled = new TaskCompletionSource();
        string r = await Combinators.Race(
            _ => Task.FromResult("fast"),
            async ct =>
            {
                ct.Register(() => loserCanceled.TrySetResult());
                await Task.Delay(Timeout.Infinite, ct);
                return "slow";
            });
        Assert.Equal("fast", r);
        await loserCanceled.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task When_each_yields_in_completion_order()
    {
        var a = new TaskCompletionSource<string>();
        var b = new TaskCompletionSource<string>();
        Task<List<string>> order = Combinators.InCompletionOrder(a.Task, b.Task);
        b.SetResult("b");
        a.SetResult("a");
        Assert.Equal(new[] { "b", "a" }, await order);
    }

    [Fact]
    public async Task Wait_async_times_out_on_fake_time()
    {
        var time = new FakeTimeProvider();
        Task<string> r = Combinators.WithTimeout(new TaskCompletionSource<string>().Task, TimeSpan.FromSeconds(5), time);
        time.Advance(TimeSpan.FromSeconds(4));
        Assert.False(r.IsCompleted);
        time.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal("timeout", await r);
    }
}

public class ContextTests
{
    [Fact]
    public async Task Configure_await_decides_where_continuation_runs()
    {
        using var ctx = new SingleThreadContext();
        Assert.True(await ContextExamples.ContinuesOnContextThread(ctx, continueOnCapturedContext: true));
        Assert.False(await ContextExamples.ContinuesOnContextThread(ctx, continueOnCapturedContext: false));
    }

    [Fact]
    public async Task Sync_over_async_deadlocks_on_single_thread_context()
    {
        using var ctx = new SingleThreadContext(); // its thread stays blocked: a fresh context per test
        Assert.Equal("deadlock", await ContextExamples.SyncOverAsync(ctx, libraryUsesConfigureAwaitFalse: false, TimeSpan.FromMilliseconds(500)));
    }

    [Fact]
    public async Task Configure_await_false_in_library_avoids_deadlock()
    {
        using var ctx = new SingleThreadContext();
        Assert.Equal("42", await ContextExamples.SyncOverAsync(ctx, libraryUsesConfigureAwaitFalse: true, TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task Configure_await_options() => Assert.Equal((true, false), await ContextExamples.AwaitOptions());
}

public class CancellationTests
{
    [Fact]
    public async Task Timeout_is_reported_as_timeout()
    {
        var time = new FakeTimeProvider();
        Task<string> r = Cancellation.Fetch(async ct => { await Task.Delay(TimeSpan.FromSeconds(10), time, ct); return "ok"; },
            TimeSpan.FromSeconds(2), time, CancellationToken.None);
        time.Advance(TimeSpan.FromSeconds(2));
        Assert.Equal("timeout", await r);
    }

    [Fact]
    public async Task Caller_cancellation_propagates()
    {
        var time = new FakeTimeProvider();
        using var caller = new CancellationTokenSource();
        Task<string> r = Cancellation.Fetch(async ct => { await Task.Delay(TimeSpan.FromSeconds(10), time, ct); return "ok"; },
            TimeSpan.FromSeconds(2), time, caller.Token);
        caller.Cancel();
        await Assert.ThrowsAsync<TaskCanceledException>(() => r);
    }

    [Fact]
    public async Task Success_passes_through()
    {
        var time = new FakeTimeProvider();
        Assert.Equal("ok", await Cancellation.Fetch(_ => Task.FromResult("ok"), TimeSpan.FromSeconds(2), time, CancellationToken.None));
    }

    [Fact]
    public void Register_runs_in_reverse_order_and_immediately_when_late() =>
        Assert.Equal(["second", "first", "late"], Cancellation.RegisterOrder());

    [Fact]
    public async Task Exception_types() => Assert.Equal(
        new[] { "TaskCanceledException", "OperationCanceledException", "TaskCanceledException", "Canceled" },
        await Cancellation.ExceptionTypes());

    [Fact]
    public void Polling_stops_without_exception()
    {
        Assert.Equal(0, Cancellation.CountUntilCanceled(new CancellationToken(true), 100));
        Assert.Equal(100, Cancellation.CountUntilCanceled(CancellationToken.None, 100));
    }
}

public class TimersTests
{
    [Fact]
    public async Task Periodic_timer_on_fake_time()
    {
        var time = new FakeTimeProvider();
        int calls = 0;
        Task<int> poll = Timers.PollUntil(() => ++calls == 3, TimeSpan.FromSeconds(1), time);
        Assert.Equal(3, await Fake.Drive(time, poll, TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public void Itimer_ticks_and_pauses()
    {
        var time = new FakeTimeProvider();
        using var hb = new Timers.Heartbeat(time, TimeSpan.FromSeconds(1));
        time.Advance(TimeSpan.FromSeconds(3));
        Assert.Equal(3, hb.Beats);
        hb.Pause();
        time.Advance(TimeSpan.FromSeconds(3));
        Assert.Equal(3, hb.Beats);
    }

    [Fact]
    public async Task Delay_with_time_provider()
    {
        var start = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var time = new FakeTimeProvider(start);
        Task<DateTimeOffset> r = Timers.RemindAt(time, TimeSpan.FromHours(1));
        Assert.False(r.IsCompleted);
        time.Advance(TimeSpan.FromHours(1));
        Assert.Equal(start.AddHours(1), await r);
    }

    [Fact]
    public async Task System_timers_auto_reset_false_fires_once() => Assert.Equal(1, await Timers.SystemTimersOnce());
}

public class AsyncStreamsTests
{
    [Fact]
    public async Task Break_stops_fetching()
    {
        Assert.Equal(6, await AsyncStreams.SumFirst(3));
        var fetched = new List<int>();
        await foreach (int p in AsyncStreams.Pages(100, fetched.Add))
            if (p == 2) break;
        Assert.Equal([1, 2], fetched);
    }

    [Fact]
    public void Stream_is_lazy()
    {
        var fetched = new List<int>();
        _ = AsyncStreams.Pages(3, fetched.Add);
        Assert.Empty(fetched);
    }

    [Fact]
    public async Task Async_linq() => Assert.Equal(new[] { 4, 16, 36 }, await AsyncStreams.EvenSquares(6));

    [Fact]
    public async Task With_cancellation()
    {
        using var cts = new CancellationTokenSource();
        Assert.Equal(3, await AsyncStreams.CountUntilCanceled(AsyncStreams.Pages(100), cts, 3));
    }
}

public class ParallelTests
{
    [Fact]
    public async Task For_each_async_respects_degree() => Assert.InRange(await Parallelism.PeakWithForEachAsync(40, 4), 1, 4);

    [Fact]
    public async Task Semaphore_respects_degree() => Assert.InRange(await Parallelism.PeakWithSemaphore(40, 4), 1, 4);
}

public class AsyncDisposableTests
{
    [Fact]
    public async Task Disposal_order() => Assert.Equal(
        new[] { "work", "b: async dispose", "a: async dispose", "c: sync dispose" },
        await AsyncDisposal.Order());
}

public class AwaitablesTests
{
    [Fact]
    public async Task Time_span_is_awaitable() => Assert.True(await Awaitables.AwaitTimeSpan());

    [Fact]
    public async Task Reusable_signal_allocates_almost_nothing()
    {
        // Set before await: the ValueTask is already complete, so the loop stays on this thread.
        var signal = new ReusableSignal();
        for (int i = 0; i < 10; i++) { ValueTask w = signal.WaitAsync(); signal.Set(); await w; }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) { ValueTask w = signal.WaitAsync(); signal.Set(); await w; }
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public async Task Pooled_builder_returns_correct_results()
    {
        for (int i = 0; i < 100; i++) Assert.Equal(i + 1, await Awaitables.PooledAsync(i));
    }

    [Fact]
    public async Task Pooled_value_task_must_not_be_awaited_twice()
    {
        ValueTask<int> vt = Awaitables.PooledAsync(1);
        await vt;
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await vt);
    }
}

public class InternalsTests
{
    [Fact]
    public void State_machine_shape()
    {
        var (isValueType, fields) = AsyncInternals.StateMachineOf(nameof(AsyncInternals.TwoAwaits));
        Assert.Equal(["<>1__state", "<>t__builder", "<>u__1"], fields);
#if DEBUG
        Assert.False(isValueType); // class in Debug, for Edit and Continue
#else
        Assert.True(isValueType);
#endif
    }

    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, true)]
    [InlineData(8, true)]
    [InlineData(9, false)]
    [InlineData(-2, false)]
    public void Small_int_results_are_cached(int value, bool cached) => Assert.Equal(cached, AsyncInternals.SameTaskTwice(value));

    [Fact]
    public void Sync_completion_allocates_only_for_uncached_results()
    {
        long cached = AsyncInternals.BytesPerCall(() => AsyncInternals.Sync(5));
        long uncached = AsyncInternals.BytesPerCall(() => AsyncInternals.Sync(500));
        Assert.True(uncached > cached);  // a new Task<int> for 500
#if !DEBUG
        Assert.Equal(0, cached);         // in Debug the state machine is a class and is allocated even here
#endif
    }
}

public class SolutionsTests
{
    [Fact]
    public async Task Retry_backs_off_exponentially()
    {
        var time = new FakeTimeProvider();
        DateTimeOffset start = time.GetUtcNow();
        var attempts = new List<TimeSpan>();
        Task<string> r = AsyncRetry.RetryAsync(_ =>
        {
            attempts.Add(time.GetUtcNow() - start);
            return attempts.Count < 3 ? Task.FromException<string>(new IOException("flaky")) : Task.FromResult("ok");
        }, attempts: 5, TimeSpan.FromSeconds(1), time);
        Assert.Equal("ok", await Fake.Drive(time, r, TimeSpan.FromMilliseconds(100)));
        Assert.Equal([TimeSpan.Zero, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3)], attempts);
    }

    [Fact]
    public async Task Retry_gives_up()
    {
        var time = new FakeTimeProvider();
        int calls = 0;
        Task<int> r = AsyncRetry.RetryAsync<int>(_ => { calls++; throw new IOException("down"); }, 3, TimeSpan.FromSeconds(1), time);
        await Assert.ThrowsAsync<IOException>(() => Fake.Drive(time, r, TimeSpan.FromMilliseconds(500)));
        Assert.Equal(3, calls);
    }

    [Fact]
    public void Debouncer_fires_once_after_quiet_period()
    {
        var time = new FakeTimeProvider();
        int fired = 0;
        using var d = new Debouncer(time, TimeSpan.FromMilliseconds(300), () => fired++);
        d.Trigger();
        time.Advance(TimeSpan.FromMilliseconds(200));
        d.Trigger();                                   // restarts the countdown
        time.Advance(TimeSpan.FromMilliseconds(200));
        Assert.Equal(0, fired);
        time.Advance(TimeSpan.FromMilliseconds(100));
        Assert.Equal(1, fired);
        time.Advance(TimeSpan.FromSeconds(5));
        Assert.Equal(1, fired);
    }

    [Fact]
    public async Task Single_flight_shares_one_load()
    {
        var cache = new AsyncCache<string, int>();
        var gate = new TaskCompletionSource<int>();
        int loads = 0;
        Task<int>[] callers = Enumerable.Range(0, 10)
            .Select(_ => cache.GetOrAddAsync("k", _ => { Interlocked.Increment(ref loads); return gate.Task; }))
            .ToArray();
        gate.SetResult(7);
        Assert.All(await Task.WhenAll(callers), v => Assert.Equal(7, v));
        Assert.Equal(1, loads);
    }

    [Fact]
    public async Task Single_flight_forgets_failures()
    {
        var cache = new AsyncCache<string, int>();
        await Assert.ThrowsAsync<IOException>(() => cache.GetOrAddAsync("k", _ => Task.FromException<int>(new IOException())));
        Assert.Equal(5, await cache.GetOrAddAsync("k", _ => Task.FromResult(5)));
    }

    [Fact]
    public async Task Hedging_returns_first_success_and_cancels_others()
    {
        var slowCanceled = new TaskCompletionSource();
        int r = await Hedging.FirstSuccessfulAsync<int>([
            _ => Task.FromException<int>(new IOException("replica 1 down")),
            async ct => { ct.Register(() => slowCanceled.TrySetResult()); await Task.Delay(Timeout.Infinite, ct); return 1; },
            _ => Task.FromResult(3)]);
        Assert.Equal(3, r);
        await slowCanceled.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Hedging_all_fail()
    {
        var e = await Assert.ThrowsAsync<AggregateException>(() => Hedging.FirstSuccessfulAsync<int>([
            _ => Task.FromException<int>(new IOException("a")),
            _ => Task.FromException<int>(new TimeoutException("b"))]));
        Assert.Equal(2, e.InnerExceptions.Count);
    }

    private static async IAsyncEnumerable<string> Gated(string name, params Task[] gates)
    {
        for (int i = 0; i < gates.Length; i++)
        {
            await gates[i];
            yield return $"{name}{i}";
        }
    }

    [Fact]
    public async Task Merge_in_arrival_order()
    {
        var g = Enumerable.Range(0, 4).Select(_ => new TaskCompletionSource()).ToArray();
        var result = new List<string>();
        Task consume = Task.Run(async () =>
        {
            await foreach (string s in AsyncMerge.MergeAsync([Gated("a", g[0].Task, g[2].Task), Gated("b", g[1].Task, g[3].Task)]))
                lock (result) result.Add(s);
        });
        foreach (var gate in g)
        {
            int expected;
            lock (result) expected = result.Count + 1;
            gate.SetResult();
            await WaitUntil(() => { lock (result) return result.Count == expected; });
        }
        await consume.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(["a0", "b0", "a1", "b1"], result);
    }

    [Fact]
    public async Task Merge_propagates_errors()
    {
        static async IAsyncEnumerable<int> Bad() { await Task.Yield(); yield return 1; throw new IOException("source failed"); }
        await Assert.ThrowsAsync<IOException>(async () =>
        {
            await foreach (int _ in AsyncMerge.MergeAsync([Bad()])) { }
        });
    }

    [Fact]
    public async Task Auto_reset_event_releases_one_waiter_per_set()
    {
        var ev = new AsyncAutoResetEvent();
        Task w1 = ev.WaitAsync(), w2 = ev.WaitAsync();
        ev.Set();
        await w1.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(w2.IsCompleted);
        ev.Set();
        await w2.WaitAsync(TimeSpan.FromSeconds(5));
        ev.Set();                                      // nobody waits: stays signaled
        Assert.True(ev.WaitAsync().IsCompleted);
        Assert.False(ev.WaitAsync().IsCompleted);      // auto-reset
    }

    [Fact]
    public async Task Auto_reset_event_cancellation_removes_waiter()
    {
        var ev = new AsyncAutoResetEvent();
        using var cts = new CancellationTokenSource();
        Task canceled = ev.WaitAsync(cts.Token);
        Task next = ev.WaitAsync();
        cts.Cancel();
        await Assert.ThrowsAsync<TaskCanceledException>(() => canceled);
        ev.Set();                                      // goes to the next waiter, not the canceled one
        await next.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (int i = 0; i < 500 && !condition(); i++) await Task.Delay(10);
        Assert.True(condition());
    }
}
