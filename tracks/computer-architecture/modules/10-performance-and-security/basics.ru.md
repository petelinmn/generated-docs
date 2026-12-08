---
title: "Измерение производительности и аппаратные уязвимости: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Измерение производительности и аппаратные уязвимости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Интуиция о том, где программа тратит время, обычно ошибается. Измерение дёшево, а неверная оптимизация дорога.

## Бенчмарк

`timeit` повторяет код много раз. Минимум из нескольких повторов меньше зависит от помех.

```python
import timeit

setup = "data = list(range(10_000)); as_set = set(data)"
slow = min(timeit.repeat("9_999 in data", setup, number=200, repeat=5))
fast = min(timeit.repeat("9_999 in as_set", setup, number=200, repeat=5))
print(slow > 20 * fast)
```

```text
True
```

## Профилировщик

Показывает, в каких функциях проходит время и сколько раз их вызывали.

```python
import cProfile, pstats

def parse(n):
    return [str(i) for i in range(n)]

def validate(items):
    return sum(1 for x in items if x.isdigit())

def main():
    return validate(parse(50_000))

profiler = cProfile.Profile()
profiler.enable()
main()
profiler.disable()
names = {func[2] for func in pstats.Stats(profiler).stats}
print({"parse", "validate", "main"} <= names)
```

```text
True
```

## Память

```python
import tracemalloc

tracemalloc.start()
data = [bytes(1000) for _ in range(1000)]
current, peak = tracemalloc.get_traced_memory()
tracemalloc.stop()
print(current > 900_000, peak >= current)
```

```text
True True
```

## Ошибки новичка

- ❌ Один запуск как измерение → ✅ повторы и разброс.
- ❌ Сравнивать на разных машинах → ✅ одинаковые условия.
- ❌ Мерить с отладчиком или трассировкой → ✅ они искажают время.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)

## Источники

- [Python: timeit](https://docs.python.org/3/library/timeit.html)
- [Python: The Python Profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
