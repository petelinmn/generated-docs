// Solution: exercise 2 - tests that use the shared setup.
// Module: blazor/libraries/bunit (exercises)

namespace Solutions;

public sealed class S02_HeaderTests : ShopContext
{
    [Fact]
    public void Shows_the_fixed_time()
    {
        var cut = Render<Header>();

        cut.MarkupMatches("<h1>2026-01-02 03:04</h1>");
    }

    [Fact]
    public void Tracks_the_view_once()
    {
        var cut = Render<Header>();
        cut.Render();

        var call = Assert.Single(JSInterop.Invocations, i => i.Identifier == "analytics.track");
        Assert.Equal("header", call.Arguments[0]);
    }
}
