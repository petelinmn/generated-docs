---
title: "Инструментирование приложений"
lang: ru
track: observability
kind: module
doc: overview
slug: 09-instrumenting-applications
part: 2
levels: [1, 2, 3, 4]
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-30
---

# Инструментирование приложений

🌐 **Русский** · [English](overview.en.md)

## Коротко

Фреймворки дают метрики и span о транспорте, а **бизнес-смысл** добавляете вы: счётчики заказов, длительность операций, атрибуты. В .NET для этого есть `Meter` и `ActivitySource`, в Python — клиент Prometheus или OpenTelemetry.

## Ключевые идеи

- Транспорт — автоматически, смысл — вручную
- Инструменты создают один раз
- Без слушателя всё дёшево
- Метки ограничены
- Источники нужно подключить

## Минимальный пример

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

## Когда это нужно

- **Всегда:** RED на границах сервиса и главные бизнес-события.
- **Не стоит:** измерять всё подряд.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | .NET и Python на примерах |
| [2. Продвинутая](advanced.ru.md) | что измерять, имена |
| [3. Экспертная](expert.ru.md) | стоимость, экспорт, тесты |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: SLI и SLO](../10-slo/overview.ru.md)
- [Prometheus](../02-prometheus/overview.ru.md)
- [C#](../../../csharp/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [11 · Наблюдаемость (Rust web)](../../../rust-web/modules/11-observability/overview.ru.md)
- [13 · Эксплуатация (FastAPI)](../../../fastapi/modules/13-production/overview.ru.md)
- [12 · Наблюдаемость (Go web)](../../../go-web/modules/12-observability/overview.ru.md)
