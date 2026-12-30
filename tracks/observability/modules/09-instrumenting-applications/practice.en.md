---
title: "Practicum: Instrumenting applications"
lang: en
track: observability
kind: module
doc: practice
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-30
---

# Practicum: Instrumenting applications

🌐 [Русский](practice.ru.md) · **English**

Instrumentation in .NET (`Meter`, `ActivitySource`) and metrics exposition in Python. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: .NET SDK 10+, Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install -q "prometheus-client==0.27.*"
```

## Part 1. .NET

`instrument.cs`:

```bash
cat > instrument.cs <<'EOF'
#:property PublishAot=false
using System.Diagnostics;
using System.Diagnostics.Metrics;

var meter = new Meter("Shop");
var orders = meter.CreateCounter<int>("shop.orders", "{order}");
var duration = meter.CreateHistogram<double>("shop.checkout.duration", "s");
var source = new ActivitySource("Shop");

// a listener stands where an exporter would be
using var meterListener = new MeterListener();
meterListener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Shop") l.EnableMeasurementEvents(instrument);
};
meterListener.SetMeasurementEventCallback<int>((i, value, tags, _) => Print(i.Name, value, tags));
meterListener.SetMeasurementEventCallback<double>((i, value, tags, _) => Print(i.Name, value, tags));
meterListener.Start();

Console.WriteLine($"without listener: {source.StartActivity("checkout")?.OperationName ?? "null"}");

using var activityListener = new ActivityListener
{
    ShouldListenTo = s => s.Name == "Shop",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = a => Console.WriteLine(
        $"span {a.OperationName} status={a.Status} tags={string.Join(",", a.TagObjects.Select(t => $"{t.Key}={t.Value}"))}")
};
ActivitySource.AddActivityListener(activityListener);

using (var activity = source.StartActivity("checkout"))
{
    activity?.SetTag("order.items", 3);
    orders.Add(1, new KeyValuePair<string, object?>("status", "paid"));
    duration.Record(0.25);
    activity?.SetStatus(ActivityStatusCode.Ok);
}

static void Print<T>(string name, T value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
{
    var text = string.Join(",", tags.ToArray().Select(t => $"{t.Key}={t.Value}"));
    Console.WriteLine(FormattableString.Invariant($"metric {name} {value} {text}"));
}
EOF
```

```bash
dotnet run instrument.cs
```

```text
without listener: null
metric shop.orders 1 status=paid
metric shop.checkout.duration 0.25
span checkout status=Ok tags=order.items=3
```

**Check:** Without a listener `ActivitySource` creates no span; once subscribed, metrics and the span appear.

## Part 2. Python

`expose.py`:

```bash
cat > expose.py <<'EOF'
from prometheus_client import CollectorRegistry, Counter, Histogram, generate_latest

registry = CollectorRegistry()
orders = Counter("shop_orders", "Orders by status", ["status"], registry=registry)
duration = Histogram("shop_checkout_duration_seconds", "Checkout time",
                     buckets=(0.1, 0.5, 1.0), registry=registry)

orders.labels("paid").inc()
orders.labels("failed").inc()
with_value = [0.05, 0.3, 2.0]
for seconds in with_value:
    duration.observe(seconds)

for line in generate_latest(registry).decode().splitlines():
    if "_created" not in line:
        print(line)
EOF
```

```bash
python expose.py
```

```text
# HELP shop_orders_total Orders by status
# TYPE shop_orders_total counter
shop_orders_total{status="paid"} 1.0
shop_orders_total{status="failed"} 1.0
# HELP shop_checkout_duration_seconds Checkout time
# TYPE shop_checkout_duration_seconds histogram
shop_checkout_duration_seconds_bucket{le="0.1"} 1.0
shop_checkout_duration_seconds_bucket{le="0.5"} 2.0
shop_checkout_duration_seconds_bucket{le="1.0"} 2.0
shop_checkout_duration_seconds_bucket{le="+Inf"} 3.0
shop_checkout_duration_seconds_count 3.0
shop_checkout_duration_seconds_sum 2.35
```

**Check:** This is the text Prometheus scrapes.

## Cleaning up

```bash
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [Instrumenting applications](overview.en.md)
