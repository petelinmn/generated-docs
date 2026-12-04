---
title: "Производительность: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2, NumPy 2.5.

## Память и tracemalloc

```python
import tracemalloc


class Point:
    def __init__(self, x, y):
        self.x, self.y = x, y


class SlotPoint:
    __slots__ = ("x", "y")

    def __init__(self, x, y):
        self.x, self.y = x, y


def measure(cls) -> int:
    tracemalloc.start()
    objs = [cls(i, i) for i in range(100_000)]
    current, _peak = tracemalloc.get_traced_memory()
    tracemalloc.stop()
    return current // 1024


plain, slots = measure(Point), measure(SlotPoint)
print("slots use less than 70%:", slots < plain * 0.7)
```

```text
slots use less than 70%: True
```

`tracemalloc` отслеживает выделения памяти интерпретатором: `get_traced_memory()` возвращает текущий и пиковый объём, снимки показывают, где память выделена:

```python
import tracemalloc

tracemalloc.start()
cache = {i: str(i) * 10 for i in range(50_000)}
names = [f"user-{i}" for i in range(50_000)]
snapshot = tracemalloc.take_snapshot()
for stat in snapshot.statistics("lineno")[:2]:
    frame = stat.traceback[0]
    print(f"line {frame.lineno}: {stat.size // 1024 // 100 * 100}+ KiB in {stat.count // 1000}k+ blocks")
```

```text
line 4: 8400+ KiB in 98k+ blocks
line 5: 2900+ KiB in 50k+ blocks
```

Для поиска утечек сравнивают два снимка: `snapshot2.compare_to(snapshot1, "lineno")`.

Генераторы экономят память, когда промежуточный список не нужен:

```python
import tracemalloc

tracemalloc.start()
total = sum([x * x for x in range(1_000_000)])      # builds the whole list
_, peak_list = tracemalloc.get_traced_memory()
tracemalloc.reset_peak()
total2 = sum(x * x for x in range(1_000_000))       # one item at a time
_, peak_gen = tracemalloc.get_traced_memory()
print(total == total2, "list peak > 1 MiB:", peak_list > 2**20, "| generator peak < 10 KiB:", peak_gen < 10 * 1024)
```

```text
True list peak > 1 MiB: True | generator peak < 10 KiB: True
```

## Сэмплирующий профилировщик

`cProfile` перехватывает каждый вызов и сам замедляет программу. **Сэмплирующий** профилировщик несколько тысяч раз в секунду снимает стек программы со стороны и почти не влияет на неё. В Python 3.15 он встроен (PEP 799, модуль `profiling.sampling`; `cProfile` доступен также как `profiling.tracing`):

`work.py`:

```python
def slow(n: int) -> int:
    return sum(i * i for i in range(n))


for _ in range(30):
    slow(200_000)
```

```console
$ python -m profiling.sampling run work.py
Profile Stats:
       nsamples   sample%  tottime (ms)    cumul%  cumtime (ms)  filename:lineno(function)
        122/196      62.2       122.000     100.0       196.000  work.py:2(slow)
          74/74      37.8        74.000      37.8        74.000  work.py:2(slow.<locals>.<genexpr>)
          0/196       0.0         0.000     100.0       196.000  work.py:6(<module>)
…
```

- `attach <pid>` подключается к уже работающему процессу — профиль «живого» сервиса без перезапуска.
- `--flamegraph`, `--gecko` (Firefox Profiler), `--live` (интерфейс как у `top`) — форматы вывода.
- Для старых версий Python то же делают внешние инструменты: py-spy, Scalene, Austin.

## Время импорта

```console
$ python -X importtime -c "import json"
import time: self [us] | cumulative | imported package
import time:        61 |         61 |       _json
import time:       473 |        533 |     json.scanner
import time:       546 |       8670 |   json.decoder
import time:       474 |        474 |   json.encoder
import time:       412 |       9556 | json
```

`-X importtime` печатает время импорта каждого модуля (`self` — собственное, `cumulative` — с зависимостями). Медленный старт CLI часто лечится ленивыми импортами внутри функций.

## NumPy и векторизация

```python
import timeit

import numpy as np

values = list(range(1_000_000))
arr = np.arange(1_000_000, dtype=np.int64)

py_time = min(timeit.repeat(lambda: sum(v * v for v in values), number=3, repeat=3))
np_time = min(timeit.repeat(lambda: int((arr * arr).sum()), number=3, repeat=3))
print(sum(v * v for v in values) == int((arr * arr).sum()))
print("NumPy at least 10x faster:", np_time * 10 < py_time)
```

```text
True
NumPy at least 10x faster: True
```

Векторизация заменяет цикл Python одной операцией над массивом, которая выполняется в C над непрерывным блоком памяти. Подробнее — [21 · Анализ данных](../21-data-analysis/overview.ru.md).

## Локальные имена и встроенные функции

```python
import math
import timeit


def global_lookup(n: int) -> float:
    total = 0.0
    for i in range(n):
        total += math.sqrt(i)           # two lookups: global math, attribute sqrt
    return total


def local_lookup(n: int) -> float:
    sqrt = math.sqrt                    # one lookup before the loop
    total = 0.0
    for i in range(n):
        total += sqrt(i)
    return total


def builtin_map(n: int) -> float:
    return sum(map(math.sqrt, range(n)))


times = {f.__name__: min(timeit.repeat(lambda: f(100_000), number=10, repeat=5))
         for f in (global_lookup, local_lookup, builtin_map)}
print(round(global_lookup(10), 6) == round(local_lookup(10), 6) == round(builtin_map(10), 6))
print("fastest:", min(times, key=times.get))
```

```text
True
fastest: builtin_map
```

Поиск локального имени быстрее глобального, а атрибута — ещё медленнее; в горячих циклах иногда выносят `sqrt = math.sqrt` наружу. Выигрыш небольшой и с каждой версией CPython меньше: специализирующий интерпретатор кэширует такие поиски. Сначала — алгоритм.

## Best practices

- Профиль → гипотеза → изменение → замер → тесты.
- Бенчмарк — на реалистичных данных и в той же версии Python, что и в production.
- Память — `tracemalloc` и снимки, а не `getsizeof`.
- Горячие числовые циклы — в NumPy; для остального — компиляция только при необходимости.
- Фиксируйте выигрыш бенчмарком в репозитории (например, `pytest-benchmark` или `pyperf`).

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [17 · Модель данных: `__slots__`](../17-data-model-internals/advanced.ru.md#__slots__)
- [C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)

## Источники

- [tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [PEP 799: A dedicated profiling package](https://peps.python.org/pep-0799/)
- [profiling.sampling](https://docs.python.org/3.15/library/profiling.sampling.html)
- [Command line: -X importtime](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
- [NumPy: Broadcasting and vectorization](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [py-spy](https://github.com/benfred/py-spy)
