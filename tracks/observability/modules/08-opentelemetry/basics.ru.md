---
title: "OpenTelemetry: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Распределённая трассировка](../07-distributed-tracing/overview.ru.md) · **Время:** ~2 ч

Модуль о частях OpenTelemetry и общих для сигналов понятиях. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Метрики через SDK

`metrics.py`:

```python
from opentelemetry.sdk.metrics import MeterProvider
from opentelemetry.sdk.metrics.export import InMemoryMetricReader
from opentelemetry.sdk.metrics.view import ExplicitBucketHistogramAggregation, View
from opentelemetry.sdk.resources import Resource

reader = InMemoryMetricReader()
provider = MeterProvider(
    resource=Resource.create({"service.name": "checkout", "service.version": "1.4.0"}),
    metric_readers=[reader],
    views=[View(instrument_name="http.server.request.duration",
                aggregation=ExplicitBucketHistogramAggregation([0.1, 0.5, 1.0]))])

meter = provider.get_meter("checkout")
orders = meter.create_counter("shop.orders", unit="{order}")
duration = meter.create_histogram("http.server.request.duration", unit="s")

orders.add(1, {"status": "paid"})
orders.add(2, {"status": "paid"})
orders.add(1, {"status": "failed"})
for seconds in (0.05, 0.3, 0.4, 2.0):
    duration.record(seconds, {"http.request.method": "POST"})

data = reader.get_metrics_data().resource_metrics[0]
print("service:", data.resource.attributes["service.name"], data.resource.attributes["service.version"])
for metric in data.scope_metrics[0].metrics:
    for point in metric.data.data_points:
        if hasattr(point, "value"):
            print(metric.name, dict(point.attributes), point.value)
        else:
            print(metric.name, "count", point.count, "bounds", list(point.explicit_bounds),
                  "buckets", list(point.bucket_counts))
```

```text
service: checkout 1.4.0
shop.orders {'status': 'paid'} 3
shop.orders {'status': 'failed'} 1
http.server.request.duration count 4 bounds [0.1, 0.5, 1.0] buckets [1, 2, 0, 1]
```

- **Resource** описывает, кто шлёт данные: `service.name`, версия.
- **Instrument** (счётчик, гистограмма) принимает измерения с атрибутами.
- **Reader** и экспортёр забирают агрегированные точки.
- **View** меняет агрегацию — здесь границы гистограммы.

## API без SDK

```python
from opentelemetry import trace

tracer = trace.get_tracer("library")                # a library depends only on the API
with tracer.start_as_current_span("work") as span:
    print(type(span).__name__, span.get_span_context().is_valid, span.is_recording())
```

```text
NonRecordingSpan False False
```

Без настроенного SDK вызовы ничего не делают: библиотеку можно инструментировать и не навязывать зависимости.

## Что запомнить

- API отдельно от SDK
- Resource называет источник
- OTLP — общий протокол
- Соглашения делают данные сравнимыми
- Бэкенд заменяем

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [What is OpenTelemetry?](https://opentelemetry.io/docs/what-is-opentelemetry/)
- [OpenTelemetry Python](https://opentelemetry.io/docs/languages/python/)
- [OTLP specification](https://opentelemetry.io/docs/specs/otlp/)
- [Semantic conventions](https://opentelemetry.io/docs/specs/semconv/)
- [SDK environment variables](https://opentelemetry.io/docs/specs/otel/configuration/sdk-environment-variables/)
