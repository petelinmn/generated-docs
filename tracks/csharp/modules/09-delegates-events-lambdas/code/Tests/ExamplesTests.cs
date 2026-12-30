using Examples;

namespace Tests;

public class DelegatesTests
{
    [Fact]
    public void Method_group_and_lambda_fit_the_same_delegate() => Assert.Equal((5, 6), Delegates.Run());

    [Theory]
    [InlineData(-1, "negative")]
    [InlineData(0, "zero")]
    [InlineData(1, "positive")]
    public void Statement_lambda(int n, string expected) => Assert.Equal(expected, Delegates.Describe(n));

    [Fact]
    public void Behaviour_is_passed_as_a_parameter() =>
        Assert.Equal([2, 4], Delegates.Filter([1, 2, 3, 4], x => x % 2 == 0));
}

public class EventsTests
{
    [Fact]
    public void Multicast_calls_handlers_in_subscription_order() => Assert.Equal("ABC", Multicast.Run());

    [Fact]
    public void Event_reaches_subscribers()
    {
        var counter = new Counter();
        counter.Click();                       // no subscribers: must not throw
        var clicks = 0;
        counter.Clicked += () => clicks++;
        counter.Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Event_args_carry_the_value()
    {
        var publisher = new Publisher();
        var seen = 0;
        publisher.Changed += (_, e) => seen = e.Value;
        publisher.Set(5);
        Assert.Equal(5, seen);
    }
}

public class ClosuresTests
{
    [Fact]
    public void Lambda_changes_the_captured_variable() => Assert.Equal(2, Closures.Increment());
}
