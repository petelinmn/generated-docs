---
title: "Производительность: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [02 · Типы и структуры данных](../02-types-and-data-structures/basics.ru.md). Примеры запускались на Python 3.15.2. Время зависит от машины, поэтому примеры печатают сравнения, а не числа; профили — реальные, но числа в них меняются от запуска к запуску.

## Сначала измерить

```python
import time

start = time.perf_counter()                  # monotonic, high resolution
total = sum(i * i for i in range(1_000_000))
elapsed = time.perf_counter() - start
print(total, "took under a second:", elapsed < 1)
```

```text
333332833333500000 took under a second: True
```

`time.perf_counter()` — монотонные часы высокого разрешения для замеров. `time.time()` для этого не подходит: системные часы могут сдвигаться.

## timeit

```python
import timeit

data = list(range(10_000))
as_set = set(data)
t_list = min(timeit.repeat("9_999 in data", globals=globals(), number=1_000, repeat=5))
t_set = min(timeit.repeat("9_999 in as_set", globals=globals(), number=1_000, repeat=5))
print("set lookup faster than list:", t_set * 50 < t_list)
```

```text
set lookup faster than list: True
```

`timeit` выполняет код много раз, на время замера отключает сборщик мусора, а `repeat` повторяет серию; берут **минимум** — он меньше всего искажён шумом. Из командной строки:

```console
$ python -m timeit "sum(range(1000))"
100000 loops, best of 5: 3.36 usec per loop
```

## cProfile

Профилировщик показывает, какие функции сколько раз вызывались и сколько заняли.

`report.py`:

```python
def parse(line: str) -> list[int]:
    return [int(x) for x in line.split(",")]


def is_valid(row: list[int], seen: list[tuple]) -> bool:
    return tuple(row) not in seen              # O(n) on a list


def build(lines: list[str]) -> int:
    seen: list[tuple] = []
    for line in lines:
        row = parse(line)
        if is_valid(row, seen):
            seen.append(tuple(row))
    return len(seen)


LINES = [f"{i % 700},{i % 3},{i % 5}" for i in range(4_000)]
```

```python
import cProfile
import pstats

from report import LINES, build

with cProfile.Profile() as pr:
    build(LINES)
stats = pstats.Stats(pr).sort_stats("cumulative")
stats.print_stats(5)
```

```text
         14104 function calls in 0.046 seconds
…
   ncalls  tottime  percall  cumtime  percall filename:lineno(function)
        1    0.002    0.002    0.046    0.046 report.py:9(build)
     4000    0.042    0.000    0.042    0.000 report.py:5(is_valid)
     4000    0.002    0.000    0.003    0.000 report.py:1(parse)
     4000    0.001    0.000    0.001    0.000 {method 'split' of 'str' objects}
     2100    0.000    0.000    0.000    0.000 {method 'append' of 'list' objects}
```

| Столбец | Значение |
|---|---|
| `ncalls` | число вызовов |
| `tottime` | время в самой функции без вложенных вызовов |
| `cumtime` | время вместе с вложенными вызовами |
| `percall` | среднее на вызов |

Почти всё время уходит на `is_valid` — проверку `in` по списку. Исправление — другая структура данных:

```python
import timeit

from report import LINES, parse


def build_fast(lines: list[str]) -> int:
    seen: set[tuple] = set()                    # O(1) membership
    for line in lines:
        seen.add(tuple(parse(line)))
    return len(seen)


from report import build

assert build(LINES) == build_fast(LINES)
slow = min(timeit.repeat(lambda: build(LINES), number=3, repeat=3))
fast = min(timeit.repeat(lambda: build_fast(LINES), number=3, repeat=3))
print("same result:", build(LINES), "| at least 5x faster:", fast * 5 < slow)
```

```text
same result: 2100 | at least 5x faster: True
```

```console
$ python -m cProfile -s cumulative report_main.py   # the whole script
$ python -m cProfile -o out.prof report_main.py     # save for pstats / snakeviz
```

## Структуры данных

```python
import timeit
from collections import deque

items = list(range(50_000))
dq = deque(items)
t_list = timeit.timeit("items.insert(0, 1); items.pop(0)", globals=globals(), number=2_000)
t_deque = timeit.timeit("dq.appendleft(1); dq.popleft()", globals=globals(), number=2_000)
print("deque faster at the left end:", t_deque * 10 < t_list)
```

```text
deque faster at the left end: True
```

| Операция | `list` | `deque` | `set`/`dict` |
|---|---|---|---|
| `x in c` | O(n) | O(n) | O(1) |
| добавить в конец | O(1) | O(1) | O(1) |
| добавить/убрать в начале | O(n) | O(1) | — |
| доступ по индексу | O(1) | O(n) | — |
| сортировка | O(n log n) | — | — |

Выбор структуры данных — обычно главный рычаг производительности.

## Встроенные функции

```python
import timeit

words = [f"w{i}" for i in range(10_000)]


def concat() -> str:
    s = ""
    for w in words:
        s += w + ","
    return s


def loop_sum() -> int:
    total = 0
    for i in range(10_000):
        total += i
    return total


join = min(timeit.repeat(lambda: ",".join(words) + ",", number=200, repeat=5))
plus = min(timeit.repeat(concat, number=200, repeat=5))
builtin = min(timeit.repeat(lambda: sum(range(10_000)), number=200, repeat=5))
manual = min(timeit.repeat(loop_sum, number=200, repeat=5))
print("join faster than +=:", join < plus)
print("sum() faster than a loop:", builtin < manual)
```

```text
join faster than +=: True
sum() faster than a loop: True
```

`sum`, `min`, `max`, `sorted`, `any`, `map`, `str.join` и методы встроенных типов выполняются в C. Цикл на Python делает то же, но с интерпретатором на каждом шаге.

## Кэширование

```python
from functools import cache


calls = 0


@cache
def fib(n: int) -> int:
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(fib(90), "calls:", calls, fib.cache_info())
```

```text
2880067194370816120 calls: 91 CacheInfo(hits=88, misses=91, maxsize=None, currsize=91)
```

`functools.cache` (без ограничения размера) и `lru_cache(maxsize=…)` запоминают результаты чистых функций. Аргументы должны быть хешируемыми.

## Частые ошибки

- Оптимизировать без профиля.
- Мерить один запуск через `time.time()`.
- `x in list` в цикле — квадратичная сложность.
- Строки через `+=` в цикле вместо `join`.
- Кэшировать функцию с побочными эффектами или изменяемыми аргументами.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): память, сэмплирование, NumPy
- [12 · Тестирование с pytest](../12-testing-pytest/overview.ru.md) — сначала тесты, потом оптимизация

## Источники

- [timeit](https://docs.python.org/3/library/timeit.html)
- [The Python Profilers (cProfile, pstats)](https://docs.python.org/3/library/profile.html)
- [time.perf_counter](https://docs.python.org/3/library/time.html#time.perf_counter)
- [functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [Python Wiki: TimeComplexity](https://wiki.python.org/moin/TimeComplexity)
