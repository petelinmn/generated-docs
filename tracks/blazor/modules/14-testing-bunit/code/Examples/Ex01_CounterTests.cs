// Example: render, find, click, assert.
// Module: blazor/14-testing-bunit (basics)

namespace Examples;

public sealed class Ex01_CounterTests : BunitContext
{
    [Fact]
    public void Click_increments_the_value()
    {
        var cut = Render<Counter>();

        cut.Find("button").Click();

        cut.Find("#count").MarkupMatches("<p id=\"count\">Count: 1</p>");
    }

    [Fact]
    public void Parameters_and_callbacks()
    {
        var reported = new List<int>();
        var cut = Render<Counter>(p => p
            .Add(c => c.Step, 5)
            .Add(c => c.Changed, value => reported.Add(value)));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal([5, 10], reported);
    }

    [Fact]
    public void New_parameters_keep_the_state()
    {
        var cut = Render<Counter>();
        cut.Find("button").Click();

        cut.Render(p => p.Add(c => c.Step, 10));
        cut.Find("button").Click();

        Assert.Equal("Count: 11", cut.Find("#count").TextContent);
    }
}
