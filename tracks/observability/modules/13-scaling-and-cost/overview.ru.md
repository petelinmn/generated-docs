---
title: "Масштаб и стоимость"
lang: ru
track: observability
kind: module
doc: overview
slug: 13-scaling-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-30
---

# Масштаб и стоимость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стоимость метрик определяет **кардинальность** (число рядов), логов — объём и индексирование, трасс — доля сохраняемых. Долгое хранение выносят в системы вроде Thanos и Mimir.

## Ключевые идеи

- Стоимость задают метки
- Идентификаторам место в логах и span
- Интервал и срок — прямые рычаги
- Долгое хранение отдельно
- Расходы должны быть видны

## Минимальный пример

```python
from prometheus_client import CollectorRegistry, Counter, generate_latest


def series(label_names, rows):
    registry = CollectorRegistry()
    counter = Counter("http_requests", "Requests", label_names, registry=registry)
    for row in rows:
        counter.labels(*[row[name] for name in label_names]).inc()
    text = generate_latest(registry).decode()
    return sum(line.startswith("http_requests_total") for line in text.splitlines())


rows = [{"method": ("GET", "POST")[i % 2], "status": ("200", "404", "500")[i % 3],
         "user_id": str(i % 5000), "path": f"/orders/{i % 2000}", "route": "/orders/{id}"}
        for i in range(30_000)]

for labels in (["method"], ["method", "status"], ["method", "status", "route"],
               ["method", "status", "path"], ["method", "status", "user_id"]):
    print(f"{'+'.join(labels):26}{series(labels, rows):6} series")
```

```text
method                         2 series
method+status                  6 series
method+status+route            6 series
method+status+path          6000 series
method+status+user_id      15000 series
```

## Когда это нужно

- **Считать заранее:** перед новой меткой и новым источником.
- **Не экономить:** на данных, без которых не расследовать инцидент.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | кардинальность на примере |
| [2. Продвинутая](advanced.ru.md) | объём и рычаги |
| [3. Экспертная](expert.ru.md) | долгое хранение, масштаб |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: профилирование](../14-profiling/overview.ru.md)
- [Трассировка: сэмплирование](../07-distributed-tracing/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Облака](../../../cloud/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
