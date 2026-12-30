using Examples;

namespace Tests;

// No timing assertions: gates and infinite delays make the order deterministic.
public class AwaitFlowTests
{
    [Fact]
    public async Task Result_of_async_method() => Assert.Equal(42, await AwaitFlow.GetNumberAsync());

    [Fact]
    public async Task Control_returns_to_the_caller_at_the_first_incomplete_await()
    {
        var gate = new TaskCompletionSource();
        var trace = AwaitFlow.TraceAsync(gate.Task);
        Assert.False(trace.IsCompleted);
        gate.SetResult();
        var log = await trace;
        Assert.Equal(["before await", "returned to caller", "after await"], log);
    }
}

public class CompositionTests
{
    [Fact]
    public async Task WhenAll_keeps_argument_order()
    {
        var results = await Composition.BothAsync();
        Assert.Equal([10, 20], results);
    }

    [Fact]
    public async Task WhenAny_returns_the_first_finished() => Assert.True(await Composition.FastWinsAsync());
}

public class ErrorsAndCancellationTests
{
    [Fact]
    public async Task Exception_is_rethrown_at_await() =>
        Assert.Equal("boom", (await Assert.ThrowsAsync<InvalidOperationException>(ErrorsAndCancellation.Fail)).Message);

    [Fact]
    public async Task Cancellation_stops_the_loop()
    {
        using var cts = new CancellationTokenSource(100);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ErrorsAndCancellation.Loop(cts.Token));
    }

    [Fact]
    public async Task Task_Run_uses_the_pool() => Assert.True(await ErrorsAndCancellation.OnPoolThreadAsync());
}
