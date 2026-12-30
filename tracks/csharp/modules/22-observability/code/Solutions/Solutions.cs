// Solutions to the exercises of csharp/22-observability.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Solutions;

public sealed class DatabaseState { public bool IsUp { get; set; } = true; }

public static class Exercises
{
    // Exercise 1: record tagged counter measurements and read them with a MeterListener.
    public static IReadOnlyList<string> RecordOrders()
    {
        using var meter = new Meter("Demo.Shop", "1.0.0");
        var orders = meter.CreateCounter<long>("shop.orders", unit: "{order}", description: "Placed orders");
        var recorded = new List<string>();
        using var listener = new MeterListener();
        // Compare the instance, not the name: another meter with the same name must not be counted.
        listener.InstrumentPublished = (inst, l) => { if (ReferenceEquals(inst.Meter, meter)) l.EnableMeasurementEvents(inst); };
        listener.SetMeasurementEventCallback<long>((inst, v, tags, _) =>
            recorded.Add($"{inst.Name}={v} [{string.Join(",", tags.ToArray().Select(t => $"{t.Key}:{t.Value}"))}]"));
        listener.Start();

        orders.Add(1, new KeyValuePair<string, object?>("region", "eu"));
        orders.Add(2, new KeyValuePair<string, object?>("region", "us"));
        return recorded;
    }

    // Exercise 2: liveness never depends on external systems, readiness does.
    public static void AddHealth(IServiceCollection services, DatabaseState db) =>
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("ok"), tags: ["live"])
            .AddCheck("db", () => db.IsUp ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("db down"),
                tags: ["ready"]);

    public static void MapHealth(WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = r => r.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });
    }

    // Exercise 3: parent/child spans, tags, events and an error status.
    public static IReadOnlyList<string> NestedSpans()
    {
        using var source = new ActivitySource("Demo.Shop");
        var spans = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => ReferenceEquals(s, source),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = spans.Add
        };
        ActivitySource.AddActivityListener(listener);

        using (var parent = source.StartActivity("PlaceOrder", ActivityKind.Server))
        {
            parent?.SetTag("order.id", 42);
            using (var child = source.StartActivity("SaveToDb"))
            {
                child?.SetTag("db.system", "sqlite");
                child?.AddEvent(new ActivityEvent("saved"));
            }
            using (var failing = source.StartActivity("Notify"))
            {
                failing?.SetStatus(ActivityStatusCode.Error, "smtp down");
            }
        }

        return spans.Select(s => $"{s.OperationName} parent={s.Parent?.OperationName ?? "-"} status={s.Status} kind={s.Kind}").ToList();
    }

    // Exercise 4: context propagation through HttpClient — one trace across both requests.
    public static void AddTracedHttp(IServiceCollection services, List<Activity> spans)
    {
        services.AddHttpClient();
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("shop-api"))
            .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation()
                .AddSource("Demo.Shop.Http").AddInMemoryExporter(spans));
    }

    private static readonly ActivitySource HttpSource = new("Demo.Shop.Http");

    public static void MapTracedHttp(WebApplication app)
    {
        app.MapGet("/inner", (HttpContext c) => $"traceparent={c.Request.Headers["traceparent"]}");
        app.MapGet("/outer", async (IHttpClientFactory f, HttpContext c) =>
        {
            using var work = HttpSource.StartActivity("business-work");
            return await f.CreateClient().GetStringAsync($"{c.Request.Scheme}://{c.Request.Host}/inner");
        });
    }

    // Exercise 5: wire the OpenTelemetry SDK to in-memory exporters (handy in tests).
    public static (List<Activity> Spans, List<Metric> Metrics) ExportInMemory()
    {
        var exportedSpans = new List<Activity>();
        var exportedMetrics = new List<Metric>();
        using var source = new ActivitySource("Demo.Shop.Export");
        using var meter = new Meter("Demo.Shop.Export");
        var orders = meter.CreateCounter<long>("shop.orders");

        using (var tracer = Sdk.CreateTracerProviderBuilder().AddSource(source.Name).AddInMemoryExporter(exportedSpans).Build())
        using (var meters = Sdk.CreateMeterProviderBuilder().AddMeter(meter.Name).AddInMemoryExporter(exportedMetrics).Build())
        {
            using (var a = source.StartActivity("Checkout")) { a?.SetTag("user", "ann"); }
            orders.Add(5, new KeyValuePair<string, object?>("region", "eu"));
            meters.ForceFlush();
        }

        return (exportedSpans, exportedMetrics);
    }
}
