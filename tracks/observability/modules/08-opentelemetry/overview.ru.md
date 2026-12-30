---
title: "OpenTelemetry"
lang: ru
track: observability
kind: module
doc: overview
slug: 08-opentelemetry
part: 2
levels: [1, 2, 3, 4]
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# OpenTelemetry

🌐 **Русский** · [English](overview.en.md)

## Коротко

**OpenTelemetry** — единый набор API, SDK и протокол **OTLP** для трасс, метрик и логов. Библиотеки зависят только от API, приложение подключает SDK и экспортёр, а бэкенд можно менять без переписывания кода.

## Ключевые идеи

- API отдельно от SDK
- Resource называет источник
- OTLP — общий протокол
- Соглашения делают данные сравнимыми
- Бэкенд заменяем

## Минимальный пример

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

## Когда это нужно

- **Новый сервис:** инструментируйте через OpenTelemetry.
- **Готовый Prometheus-клиент:** можно оставить, переход не обязателен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | метрики, resource, view, no-op |
| [2. Продвинутая](advanced.ru.md) | корреляция, настройка |
| [3. Экспертная](expert.ru.md) | OTLP, темпоральность, соглашения |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: инструментирование](../09-instrumenting-applications/overview.ru.md)
- [OpenTelemetry Collector](../11-collector/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
