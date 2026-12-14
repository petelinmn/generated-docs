// Solution: exercise 2 - test a debounce without waiting for real time.
// Module: blazor/14-testing-bunit (exercises)
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Solutions;

public sealed class S02_SearchTests : BunitContext
{
    [Fact]
    public void Only_the_last_input_is_reported_after_a_pause()
    {
        var time = new FakeTimeProvider();
        Services.AddSingleton<TimeProvider>(time);
        var searched = new List<string>();
        var cut = Render<SearchBox>(p => p.Add(c => c.Search, value => searched.Add(value)));

        cut.Find("input").Input("te");
        time.Advance(TimeSpan.FromMilliseconds(200));
        cut.Find("input").Input("tea");
        time.Advance(TimeSpan.FromMilliseconds(299));
        Assert.Empty(searched);

        time.Advance(TimeSpan.FromMilliseconds(1));

        cut.WaitForAssertion(() => Assert.Equal(["tea"], searched));
    }
}
