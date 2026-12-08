---
title: "Измерение производительности и аппаратные уязвимости: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Измерение производительности и аппаратные уязвимости: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Распределение вместо среднего

Среднее скрывает и типичный случай, и хвост.

```python
from statistics import mean, median, quantiles

latencies = [10] * 95 + [500] * 5
print(mean(latencies), median(latencies), quantiles(latencies, n=100)[98])
```

```text
34.5 10.0 500.0
```

## Где ускорять

```python
profile = {"parse": 0.15, "query": 0.70, "render": 0.15}

def overall(part, factor):
    return round(1 / (1 - profile[part] + profile[part] / factor), 2)

print(overall("parse", 10), overall("query", 2))
```

```text
1.16 1.54
```

## Аппаратные счётчики

На Linux `perf stat` показывает такты, инструкции, промахи кеша и переходов. Пример расчёта показателей:

```python
cycles, instructions = 8_000_000, 4_000_000
branches, branch_misses = 800_000, 80_000
references, cache_misses = 1_000_000, 200_000

print("IPC", instructions / cycles)
print("branch miss %", 100 * branch_misses / branches)
print("cache miss %", 100 * cache_misses / references)
```

```text
IPC 0.5
branch miss % 10.0
cache miss % 20.0
```

## Постоянное время

Если сравнение секрета обрывается на первом различии, время выдаёт, сколько символов угадано.

```python
def leaky_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return True, steps

print(leaky_equal(b"secret", b"axxxxx"), leaky_equal(b"secret", b"secrex"))

import hmac
print(hmac.compare_digest(b"secret", b"secrex"))
```

```text
(False, 1) (False, 6)
False
```

## Лучшие практики

- Формулировать цель: что и насколько должно стать быстрее.
- Менять по одному фактору.
- Хранить бенчмарки рядом с кодом.

## Частые ошибки

- ❌ Оптимизировать то, что занимает 2% → ✅ идти по профилю.
- ❌ Игнорировать прогрев и JIT → ✅ учитывать стадии.

## Сравнение с другими треками

Для .NET стандартом микробенчмарков служит BenchmarkDotNet.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Python: производительность](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [perf wiki: Tutorial](https://perfwiki.github.io/main/tutorial/)
- [Python: statistics](https://docs.python.org/3/library/statistics.html)
- [BenchmarkDotNet: Getting started](https://benchmarkdotnet.org/articles/guides/getting-started.html)
