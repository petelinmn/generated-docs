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
updated: 2026-12-28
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

Время программы: разбор 15%, запрос 70%, отрисовка 15%. Общее ускорение по закону Амдала — 1 / (1 − p + p / k), где p — доля части, k — во сколько раз она ускорена:

| Что ускоряют | Расчёт | Программа быстрее |
|---|---|---|
| разбор в 10 раз | 1 / (0,85 + 0,015) | в 1,16 раза |
| запрос в 2 раза | 1 / (0,30 + 0,35) | в 1,54 раза |

## Аппаратные счётчики

На Linux `perf stat` показывает такты, инструкции, промахи кеша и переходов. Пример расчёта показателей:

| Счётчики | Показатель | Значение |
|---|---|---|
| 4 000 000 инструкций за 8 000 000 тактов | IPC, инструкций на такт | 0,5 |
| 80 000 ошибок на 800 000 переходов | доля неверно предсказанных переходов | 10% |
| 200 000 промахов на 1 000 000 обращений к кешу | доля промахов | 20% |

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
