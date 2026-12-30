using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_composition_order_matters()
    {
        Func<int, int> inc = x => x + 1, dbl = x => x * 2;
        Assert.Equal(12, Exercises.Compose(inc, dbl)(5));
        Assert.Equal(11, Exercises.Compose(dbl, inc)(5));
        Assert.Equal([4, 6, 8], new[] { 1, 2, 3 }.Select(Exercises.Compose(inc, dbl)));
    }

    [Fact]
    public void S02_button_event()
    {
        var button = new Button();
        var clicks = 0;
        var last = "";
        button.Clicked += (_, e) => { clicks++; last = e.Label; };
        button.Click("OK");
        button.Click("Cancel");
        Assert.Equal((2, "Cancel"), (clicks, last));
    }

    [Fact]
    public void S03_all_handlers_run_and_errors_are_collected()
    {
        var log = new List<string>();
        Action action = () => log.Add("first");
        action += () => throw new InvalidOperationException("boom");
        action += () => log.Add("third");

        var error = Assert.Throws<AggregateException>(() => Exercises.InvokeAll(action));
        Assert.Equal(["first", "third"], log);
        Assert.Equal("boom", Assert.Single(error.InnerExceptions).Message);
    }

    [Fact]
    public void S04_closure_in_a_loop()
    {
        Assert.Equal([3, 3, 3], Exercises.SharedVariable().Select(f => f()));
        Assert.Equal([0, 1, 2], Exercises.CopyPerIteration().Select(f => f()));
    }

    [Fact]
    public void S05_disposing_unsubscribes_once()
    {
        var publisher = new Publisher();
        var received = new List<string>();
        var subscription = publisher.Subscribe(received.Add);
        publisher.Publish("a");
        subscription.Dispose();
        subscription.Dispose();
        publisher.Publish("b");
        Assert.Equal(["a"], received);
        Assert.Equal(0, publisher.Count);
    }
}
