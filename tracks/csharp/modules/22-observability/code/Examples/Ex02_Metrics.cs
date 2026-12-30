// Example: a counter, a histogram and an observable gauge
// Module: csharp/22-observability (basics)
// Tests: dotnet test --filter "FullyQualifiedName~MetricTests"
using System.Diagnostics.Metrics;

namespace Examples;

public sealed class ShopMetrics : IDisposable
{
    private readonly Meter _meter;
    private readonly Counter<long> _orders;
    private readonly Histogram<double> _latency;

    public int QueueLength { get; set; }

    public ShopMetrics(string meterName = "Demo.Shop")
    {
        _meter = new Meter(meterName, "1.0.0");
        _orders = _meter.CreateCounter<long>("shop.orders", unit: "{order}", description: "Placed orders");
        _latency = _meter.CreateHistogram<double>("shop.order.duration", unit: "ms");
        _meter.CreateObservableGauge("shop.queue.length", () => QueueLength);   // read on collection
    }

    public void OrderPlaced(string region, double milliseconds)
    {
        _orders.Add(1, new KeyValuePair<string, object?>("region", region));
        _latency.Record(milliseconds);
    }

    public void Dispose() => _meter.Dispose();
}
