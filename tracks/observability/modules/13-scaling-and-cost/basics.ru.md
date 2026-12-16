---
title: "Масштаб и стоимость: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Масштаб и стоимость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Prometheus](../02-prometheus/overview.ru.md), [Логи](../05-logging/overview.ru.md) · **Время:** ~2 ч

Модуль о том, откуда берутся объёмы и как их ограничивать. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Кардинальность

Одни и те же 30 000 запросов с разными наборами меток:

`cardinality.py`:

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

Число рядов — это число различных сочетаний значений. `route` с шаблоном ничего не добавил, а `path` и `user_id` — умножили ряды в тысячи раз.

## Что запомнить

- Стоимость задают метки
- Идентификаторам место в логах и span
- Интервал и срок — прямые рычаги
- Долгое хранение отдельно
- Расходы должны быть видны

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
