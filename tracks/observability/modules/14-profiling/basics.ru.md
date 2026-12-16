---
title: "Непрерывное профилирование: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Непрерывное профилирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы наблюдаемости](../01-fundamentals/overview.ru.md) · **Время:** ~2 ч

Модуль о поиске горячего кода и выделений памяти. Вывод скопирован из запуска на Python 3.15 и .NET SDK 11; объёмы памяти на другой версии могут отличаться.

## Где тратится процессор

`cpu.py` считает вызовы с помощью `cProfile`:

```python
import cProfile
import pstats


def normalize(name):
    return name.strip().lower()


def find_duplicates_slow(names):
    result = []
    for i, name in enumerate(names):
        if normalize(name) in [normalize(n) for n in names[:i]]:     # rebuilt on every step
            result.append(name)
    return result


def find_duplicates_fast(names):
    seen, result = set(), []
    for name in names:
        key = normalize(name)
        if key in seen:
            result.append(name)
        seen.add(key)
    return result


names = [f" User{i % 900} " for i in range(1000)]
for function in (find_duplicates_slow, find_duplicates_fast):
    profile = cProfile.Profile()
    found = len(profile.runcall(function, names))
    calls = sum(v[1] for k, v in pstats.Stats(profile).stats.items() if k[2] == "normalize")
    print(f"{function.__name__}: {found} duplicates, normalize called {calls:,} times")
```

```text
find_duplicates_slow: 100 duplicates, normalize called 500,500 times
find_duplicates_fast: 100 duplicates, normalize called 1,000 times
```

Обе функции дают один результат, но первая выполняет нормализацию в 500 раз больше: список пересоздаётся на каждом шаге.

## Что запомнить

- Измеряйте до оптимизации
- Счётчики вызовов выдают алгоритм
- Память сравнивают снимками
- В продакшене — выборка
- Ожидание не видно в CPU-профиле

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Python: The Python profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [.NET: diagnostics tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [OpenTelemetry: Profiles](https://opentelemetry.io/docs/concepts/signals/profiles/)
