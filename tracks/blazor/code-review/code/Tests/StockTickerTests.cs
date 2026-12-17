// Task 02: each problem is shown on the original code and checked on the fixed one.
using System.Globalization;
using Review.Shared;
using Old = Original;
using New = Fixed;

public class StockTickerTests : BunitContext
{
    private readonly StockFeed _feed = new();

    public StockTickerTests() => Services.AddSingleton(_feed);

    [Fact]
    public async Task An_event_from_another_thread_breaks_the_original()
    {
        Render<Old.StockTicker>();

        var failure = await Assert.ThrowsAnyAsync<Exception>(() => Task.Run(() => _feed.Publish(5m)));

        Assert.Contains("Dispatcher", failure.Message);
    }

    [Fact]
    public async Task The_fixed_ticker_follows_events_from_another_thread()
    {
        var cut = Render<New.StockTicker>();

        await Task.Run(() => _feed.Publish(5m));

        cut.WaitForAssertion(() => Assert.Equal("5.00", cut.Find(".price").TextContent));
    }

    [Fact]
    public void The_current_price_is_shown_at_once_only_by_the_fixed_ticker()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            _feed.Publish(42m);

            Assert.Equal("0.00", Render<Old.StockTicker>().Find(".price").TextContent);
            Assert.Equal("42.00", Render<New.StockTicker>().Find(".price").TextContent);
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }

    [Fact]
    public async Task The_subscription_outlives_the_component()
    {
        var original = Render<Old.StockTicker>();
        Assert.Equal(1, _feed.Subscribers);
        await DisposeComponentsAsync();
        Assert.Equal(1, _feed.Subscribers);
        Assert.NotNull(original);
    }

    [Fact]
    public async Task The_fixed_ticker_unsubscribes()
    {
        Render<New.StockTicker>();
        Assert.Equal(1, _feed.Subscribers);
        await DisposeComponentsAsync();
        Assert.Equal(0, _feed.Subscribers);
    }

    [Fact]
    public void The_format_depends_on_the_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
            _feed.Publish(5m);

            Assert.Equal("0,00", Render<Old.StockTicker>().Find(".price").TextContent);
            Assert.Equal("5.00", Render<New.StockTicker>().Find(".price").TextContent);
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }
}
