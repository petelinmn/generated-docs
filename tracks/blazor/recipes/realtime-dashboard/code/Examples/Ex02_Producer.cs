// Example: a background service that produces one sample per period.
// Module: blazor/recipes/realtime-dashboard (basics)
namespace Examples;

public sealed class Ex02_Producer(
    Ex01_MetricsFeed feed,
    Ex04_ChannelFeed channels,
    TimeProvider time,
    IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var period = TimeSpan.FromMilliseconds(configuration.GetValue("PeriodMilliseconds", 1000));
        using var timer = new PeriodicTimer(period, time);
        for (long tick = 1; await timer.WaitForNextTickAsync(stoppingToken); tick++)
        {
            // A wave instead of real measurements keeps the example predictable.
            var sample = new Sample(tick, 50 + 40 * Math.Sin(tick / 5.0));
            feed.Publish(sample);
            channels.Publish(sample);
        }
    }
}
