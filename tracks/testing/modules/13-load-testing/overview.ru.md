---
title: "Нагрузочное тестирование"
lang: ru
track: testing
kind: module
doc: overview
slug: 13-load-testing
part: 3
levels: [1, 2, 3, 4]
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Нагрузочное тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Нагрузочный тест отвечает, выдержит ли система ожидаемый поток и где она ломается. Смотрят не на среднее, а на **перцентили** задержки, долю ошибок и пропускную способность. Критерии задают заранее порогами.

## Ключевые идеи

- Смотрите перцентили
- Критерии заранее
- Модель нагрузки важна
- Следите за генератором
- Только согласованные цели

## Минимальный пример

```python
import statistics

# 98 requests take 10 ms, 2 take 2 seconds
latencies = [10] * 98 + [2000] * 2
q = statistics.quantiles(latencies, n=100, method="inclusive")
print("mean", statistics.mean(latencies))
print("p50", q[49], "p95", q[94], "p99", q[98], "max", max(latencies))
```

```text
mean 49.8
p50 10.0 p95 10.0 p99 2000.0 max 2000
```

## Когда это нужно

- **Нужно:** перед ростом нагрузки, релизом критичного пути.
- **Рано:** пока нет целей по задержке и пропускной способности.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | перцентили и первый тест k6 |
| [2. Продвинутая](advanced.ru.md) | виды тестов и модели нагрузки |
| [3. Экспертная](expert.ru.md) | устройство k6, генератор |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: тестирование в production](../14-testing-in-production/overview.ru.md)
- [Observability](../../../observability/overview.ru.md)
- [Системный дизайн](../../../system-design/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
