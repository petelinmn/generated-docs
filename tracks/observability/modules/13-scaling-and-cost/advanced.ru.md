---
title: "Масштаб и стоимость: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Масштаб и стоимость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оценка объёма

`storage.py`:

```python
series, interval, retention_days, bytes_per_sample = 500_000, 15, 30, 1.5

samples_per_second = series / interval
total = samples_per_second * 86_400 * retention_days * bytes_per_sample
print(f"{samples_per_second:,.0f} samples/s")
print(f"{total / 1024**3:,.0f} GiB for {retention_days} days")

logs_gb_per_day, compression = 200, 10
print(f"logs: {logs_gb_per_day * retention_days / compression:,.0f} GB stored for {retention_days} days")
```

```text
33,333 samples/s
121 GiB for 30 days
logs: 600 GB stored for 30 days
```

Документация Prometheus называет 1–2 байта на сэмпл; реальная величина зависит от данных.

## Как снижать расходы

| Сигнал | Рычаги |
|---|---|
| метрики | убрать метки, `metric_relabel_configs`, реже собирать, recording rules |
| логи | уровни, сэмплирование повторов, меньше индексируемых меток, срок хранения |
| трассы | head или tail sampling |

## Поиск виновников

Страница TSDB Status в Prometheus показывает метрики и метки с наибольшим числом рядов.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
