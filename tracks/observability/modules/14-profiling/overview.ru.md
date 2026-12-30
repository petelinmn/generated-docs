---
title: "Непрерывное профилирование"
lang: ru
track: observability
kind: module
doc: overview
slug: 14-profiling
part: 3
levels: [1, 2, 3, 4]
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-30
---

# Непрерывное профилирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Профиль** показывает, какой код тратит процессор и память. **Непрерывное профилирование** собирает профили в продакшене с низкими накладными расходами и позволяет сравнивать их во времени.

## Ключевые идеи

- Измеряйте до оптимизации
- Счётчики вызовов выдают алгоритм
- Память сравнивают снимками
- В продакшене — выборка
- Ожидание не видно в CPU-профиле

## Минимальный пример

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

## Когда это нужно

- **Нужно:** высокий CPU, рост памяти, дорогая инфраструктура.
- **Не первый шаг:** при внешних задержках начните с трасс.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | CPU-профиль на примере |
| [2. Продвинутая](advanced.ru.md) | память и инструменты |
| [3. Экспертная](expert.ru.md) | сэмплирование, flame graph, off-CPU |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: расследование инцидентов](../15-incident-response/overview.ru.md)
- [Масштаб и стоимость](../13-scaling-and-cost/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [C#](../../../csharp/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
