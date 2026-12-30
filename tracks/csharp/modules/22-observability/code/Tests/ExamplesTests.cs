using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net;
using Examples;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests;

// Listens to exactly one source, so tests running in parallel do not see each other's spans.
internal sealed class Spans : IDisposable
{
    private readonly ActivityListener _listener;
    public List<Activity> Stopped { get; } = [];
    public ActivitySource Source { get; } = new("Demo.Shop.Tests");

    public Spans()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = s => ReferenceEquals(s, Source),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = Stopped.Add
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public void Dispose() { _listener.Dispose(); Source.Dispose(); }
}

public class LogTests
{
    [Fact]
    public void The_log_is_written_inside_a_trace()
    {
        using var spans = new Spans();
        var traceId = CorrelatedLogging.LogInside(spans.Source, NullLogger.Instance);

        Assert.Equal(32, traceId!.Length);
        Assert.Equal(traceId, Assert.Single(spans.Stopped).TraceId.ToString());
    }
}

public class MetricTests
{
    [Fact]
    public void Instruments_report_measurements()
    {
        const string name = "Demo.Shop.MetricTests";
        using var metrics = new ShopMetrics(name) { QueueLength = 3 };
        var seen = new List<string>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (i, l) => { if (i.Meter.Name == name) l.EnableMeasurementEvents(i); };
        listener.SetMeasurementEventCallback<long>((i, v, _, _) => seen.Add($"{i.Name}={v}"));
        listener.SetMeasurementEventCallback<double>((i, v, _, _) => seen.Add($"{i.Name}={v:0}"));
        listener.SetMeasurementEventCallback<int>((i, v, _, _) => seen.Add($"{i.Name}={v}"));
        listener.Start();

        metrics.OrderPlaced("eu", 12);
        listener.RecordObservableInstruments();

        Assert.Equal(["shop.orders=1", "shop.order.duration=12", "shop.queue.length=3"], seen);
    }
}

public class TracingTests
{
    [Fact]
    public void Children_belong_to_the_parent_trace()
    {
        using var spans = new Spans();
        Tracing.PlaceOrder(spans.Source);

        Assert.Equal(["SaveToDb", "Notify", "PlaceOrder"], spans.Stopped.Select(s => s.OperationName));
        var parent = spans.Stopped[^1];
        Assert.All(spans.Stopped.Take(2), child => Assert.Equal(parent.SpanId, child.ParentSpanId));
        Assert.Equal(ActivityStatusCode.Error, spans.Stopped[1].Status);
        Assert.Equal("saved", Assert.Single(spans.Stopped[0].Events).Name);
    }
}

public class HealthTests
{
    [Fact]
    public async Task A_dead_database_affects_readiness_only()
    {
        var ct = TestContext.Current.CancellationToken;
        var db = new DatabaseState();
        await using var app = await TestApp.StartAsync(s => s.AddShopHealth(db), a => a.MapShopHealth());
        var http = app.GetTestClient();

        Assert.Equal("Healthy", await http.GetStringAsync("/health/ready", ct));
        db.IsUp = false;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await http.GetAsync("/health/ready", ct)).StatusCode);
        Assert.Equal("Healthy", await http.GetStringAsync("/health/live", ct));
    }
}
