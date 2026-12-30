using Solutions;

namespace Tests;

public class SolutionsTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task S01_all_sources_start_before_any_finishes()
    {
        var first = new TaskCompletionSource<int>();
        var second = new TaskCompletionSource<int>();
        var started = 0;
        var sum = Exercises.SumAsync([
            () => { started++; return first.Task; },
            () => { started++; return second.Task; },
            () => Task.FromResult(3)]);
        Assert.Equal(2, started);
        first.SetResult(1);
        second.SetResult(2);
        Assert.Equal(6, await sum);
    }

    [Fact]
    public async Task S02_timeout_and_external_cancellation()
    {
        var error = await Assert.ThrowsAsync<TimeoutException>(() => Exercises.WithTimeoutAsync(
            async ct => { await Task.Delay(Timeout.Infinite, ct); return ""; }, TimeSpan.FromMilliseconds(50), Token));
        Assert.Equal("Operation timed out after 00:00:00.0500000.", error.Message);

        Assert.Equal("ok", await Exercises.WithTimeoutAsync(_ => Task.FromResult("ok"), TimeSpan.FromSeconds(1), Token));

        await Assert.ThrowsAsync<TaskCanceledException>(() => Exercises.WithTimeoutAsync(
            async ct => { await Task.Delay(Timeout.Infinite, ct); return ""; }, TimeSpan.FromSeconds(30), new CancellationToken(true)));
    }

    [Fact]
    public async Task S03_concurrency_is_bounded()
    {
        int running = 0, peak = 0, done = 0;
        await Exercises.ForEachLimitedAsync(Enumerable.Range(1, 10), 3, async (_, ct) =>
        {
            var now = Interlocked.Increment(ref running);
            InterlockedMax(ref peak, now);
            await Task.Delay(10, ct);
            Interlocked.Decrement(ref running);
            Interlocked.Increment(ref done);
        }, Token);
        Assert.Equal(10, done);
        Assert.InRange(peak, 1, 3);
    }

    [Fact]
    public async Task S04_retries_until_success_or_the_limit()
    {
        var result = await Exercises.RetryAsync((attempt, _) => attempt < 3
            ? Task.FromException<string>(new InvalidOperationException())
            : Task.FromResult($"ok on attempt {attempt}"), 5, TimeSpan.Zero, Token);
        Assert.Equal("ok on attempt 3", result);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Exercises.RetryAsync<string>(
            (attempt, _) => Task.FromException<string>(new InvalidOperationException($"fail {attempt}")), 3, TimeSpan.Zero, Token));
        Assert.Equal("fail 3", error.Message);
    }

    [Fact]
    public async Task S05_first_success_cancels_the_rest()
    {
        var slowCancelled = new TaskCompletionSource();
        var winner = await Exercises.FirstSuccessfulAsync<string>([
            _ => Task.FromException<string>(new InvalidOperationException("a")),
            async ct => { await Task.Delay(20, ct); return "b"; },
            async ct =>
            {
                try { await Task.Delay(Timeout.Infinite, ct); return "c"; }
                catch (OperationCanceledException) { slowCancelled.SetResult(); throw; }
            }], Token);
        Assert.Equal("b", winner);
        await slowCancelled.Task.WaitAsync(TimeSpan.FromSeconds(5), Token);

        var error = await Assert.ThrowsAsync<AggregateException>(() => Exercises.FirstSuccessfulAsync<string>([
            _ => Task.FromException<string>(new Exception("x")),
            _ => Task.FromException<string>(new Exception("y"))], Token));
        Assert.Equal(2, error.InnerExceptions.Count);
    }

    private static void InterlockedMax(ref int target, int value)
    {
        int current;
        while (value > (current = Volatile.Read(ref target)) && Interlocked.CompareExchange(ref target, value, current) != current) { }
    }
}
