using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_shortfall_and_inner_exception()
    {
        var account = new Account(100);
        var error = Assert.Throws<InsufficientFundsException>(() => account.Withdraw(130));
        Assert.Equal((30m, "Short by 30."), (error.Shortfall, error.Message));
        Assert.Equal(100, account.Balance);
        Assert.Equal("inner", new InsufficientFundsException(1, new Exception("inner")).InnerException!.Message);
    }

    [Theory]
    [InlineData(10, 2, "5", new[] { "try", "finally" })]
    [InlineData(1, 0, "error", new[] { "try", "catch", "finally" })]
    public void S02_finally_on_both_paths(int a, int b, string result, string[] stages)
    {
        var log = new List<string>();
        Assert.Equal(result, Exercises.Divide(a, b, log));
        Assert.Equal(stages, log);
    }

    [Fact]
    public void S04_retries_only_timeouts()
    {
        var calls = 0;
        Assert.Equal(3, Exercises.Retry(() => ++calls < 3 ? throw new TimeoutException() : calls, 3));

        calls = 0;
        Assert.Throws<ArgumentException>(() => Exercises.Retry<int>(() => { calls++; throw new ArgumentException("bad"); }, 3));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void S04_gives_up_after_max_attempts()
    {
        var calls = 0;
        Assert.Throws<TimeoutException>(() => Exercises.Retry<int>(() => { calls++; throw new TimeoutException(); }, 3));
        Assert.Equal(3, calls);
    }

    [Fact]
    public void S05_cleanup_error_must_not_mask_the_original()
    {
        Assert.Equal("cleanup failed", Assert.Throws<Exception>(Exercises.Bad).Message);
        Assert.Equal("original", Assert.Throws<Exception>(Exercises.Good).Message);
    }
}
