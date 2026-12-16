---
title: "Инструментирование приложений: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-16
---

# Инструментирование приложений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OpenTelemetry](../08-opentelemetry/overview.ru.md) · **Время:** ~2 ч

Модуль о собственных метриках и span. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## .NET: Meter и ActivitySource

Программа использует только стандартную библиотеку; вместо экспортёра стоят слушатели.

`instrument.cs`:

```csharp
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
```

```text
without listener: null
metric shop.orders 1 status=paid
metric shop.checkout.duration 0.25
span checkout status=Ok tags=order.items=3
```

- Без слушателя `StartActivity` возвращает `null` — поэтому всюду `activity?.`.
- `Meter` и `ActivitySource` создают один раз на приложение или через DI (`IMeterFactory`).
- OpenTelemetry подключается к ним по именам: `AddMeter("Shop")`, `AddSource("Shop")`.

## Python: клиент Prometheus

`expose.py`:

```python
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

Это тот текст, который Prometheus забирает с `/metrics`. Корзины гистограммы накопительные.

## Что запомнить

- Транспорт — автоматически, смысл — вручную
- Инструменты создают один раз
- Без слушателя всё дёшево
- Метки ограничены
- Источники нужно подключить

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [.NET: creating metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [Prometheus Python client](https://prometheus.github.io/client_python/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
