// Tests for the exercise solutions of blazor/03-data-binding-and-events.
using Solutions;

namespace Tests;

public sealed class SolutionsTests : BunitContext
{
    [Fact]
    public void Exercise1_temperature()
    {
        var cut = Render<S01_Temperature>();

        cut.Find("#c").Change("100");
        Assert.Equal("212", cut.Find("#f").GetAttribute("value"));

        cut.Find("#f").Change("-40");
        Assert.Equal("-40", cut.Find("#c").GetAttribute("value"));
    }

    [Fact]
    public void Exercise2_search_box()
    {
        var queries = new List<string>();
        var cut = Render<S02_SearchBox>(p => p.Add(x => x.OnSearch, (string q) => queries.Add(q)));

        cut.Find("input").Input("ab");
        cut.Find("input").Input(" abc ");

        Assert.Equal(["abc"], queries);
    }

    [Fact]
    public void Exercise3_quantity()
    {
        var value = 1;
        var cut = Render<S03_Quantity>(p => p
            .Add(x => x.Max, 10)
            .Bind(x => x.Value, value, next => value = next));

        cut.Find("input").Change("500");

        Assert.Equal(10, value);
        // There is no real parent here, so pass the new value back the way a parent would.
        cut.Render(p => p.Add(x => x.Value, value));
        Assert.Equal("10", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void Exercise4_busy_button()
    {
        var calls = 0;
        var gate = new TaskCompletionSource();
        var cut = Render<S04_BusyButton>(p => p.Add(x => x.Action, () => { calls++; return gate.Task; }));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal(1, calls);
        Assert.True(cut.Find("button").HasAttribute("disabled"));

        gate.SetResult();
        cut.WaitForAssertion(() => Assert.False(cut.Find("button").HasAttribute("disabled")));
    }
}
