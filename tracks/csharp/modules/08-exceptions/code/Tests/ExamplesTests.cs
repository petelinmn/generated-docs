using Examples;

namespace Tests;

public class TryCatchFinallyTests
{
    [Fact]
    public void Success_skips_catch_but_runs_finally() =>
        Assert.Equal(["try", "finally"], TryCatchFinally.Run(fail: false));

    [Fact]
    public void Failure_runs_catch_then_finally() =>
        Assert.Equal(["try", "catch: boom", "finally"], TryCatchFinally.Run(fail: true));

    [Fact]
    public void Most_specific_handler_wins()
    {
        Assert.Equal("specific", TryCatchFinally.Handler(new ArgumentNullException("p")));
        Assert.Equal("general", TryCatchFinally.Handler(new ArgumentException("x")));
    }
}

public class GuardsTests
{
    [Fact]
    public void Each_guard_throws_its_own_type()
    {
        Assert.Throws<ArgumentNullException>(() => Guards.Process(null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guards.Process("a", -1));
        Assert.Throws<ArgumentException>(() => Guards.Process("", 1));
        Assert.Equal("input", Assert.Throws<ArgumentNullException>(() => Guards.Require(null)).ParamName);
    }

    [Fact]
    public void Custom_exception_carries_data()
    {
        var error = Assert.Throws<OrderException>(() => Guards.Reject(5));
        Assert.Equal((5, "bad order"), (error.OrderId, error.Message));
    }
}

public class WrappingTests
{
    [Fact]
    public void Wrapper_keeps_the_cause()
    {
        var error = Assert.Throws<ApplicationException>(Wrapping.Wrap);
        Assert.Equal("boom", Assert.IsType<InvalidOperationException>(error.InnerException).Message);
    }

    [Fact]
    public void Only_bare_throw_keeps_the_stack_trace()
    {
        Assert.Contains(nameof(Wrapping.Thrower) + "()", StackOf(Wrapping.Rethrow));
        Assert.DoesNotContain(nameof(Wrapping.Thrower) + "()", StackOf(Wrapping.RethrowLosingStack));
    }

    private static string StackOf(Action action)
    {
        try { action(); }
        catch (Exception e) { return e.StackTrace ?? ""; }
        return "";
    }
}
