---
title: "Comprehensions и функциональный стиль: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions и функциональный стиль: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Вложенные включения

```python
matrix = [[1, 2, 3], [4, 5, 6]]

flat = [x for row in matrix for x in row]               # for clauses go left to right
transposed = [[row[i] for row in matrix] for i in range(3)]
pairs = [(a, b) for a in "ab" for b in (1, 2) if not (a == "b" and b == 1)]

print(flat)
print(transposed, list(zip(*matrix)))
print(pairs)
```

```text
[1, 2, 3, 4, 5, 6]
[[1, 4], [2, 5], [3, 6]] [(1, 4), (2, 5), (3, 6)]
[('a', 1), ('a', 2), ('b', 2)]
```

Несколько `for` читаются как вложенные циклы сверху вниз: `for row in matrix` — внешний. Включение внутри включения (`transposed`) строит вложенные списки. Больше двух уровней — повод написать цикл.

## Моржовый оператор

`:=` (Python 3.8+) присваивает и возвращает значение внутри выражения:

```python
import re

lines = ["id=17", "noise", "id=42", "id=x"]

ids = [int(m[1]) for line in lines if (m := re.fullmatch(r"id=(\d+)", line))]
print(ids)

data = [5, 12, 7, 20]
if (n := len(data)) > 3:
    print(f"too many items: {n}")
```

```text
[17, 42]
too many items: 4
```

В включении это позволяет вычислить `re.fullmatch` один раз и для фильтра, и для результата.

## reduce

```python
from functools import reduce
import operator

nums = [1, 2, 3, 4, 5]
print(reduce(operator.mul, nums))               # ((((1*2)*3)*4)*5)
print(reduce(lambda acc, x: acc + [x * 2], nums, []))
print(sum(nums), max(nums))                     # prefer the specialised built-ins
```

```text
120
[2, 4, 6, 8, 10]
15 5
```

`functools.reduce(f, it, initial)` сворачивает последовательность в одно значение. Для сумм, максимумов, склейки строк есть встроенные `sum`, `max`, `str.join` — они понятнее.

## partial

```python
from functools import partial

def power(base: float, exp: float) -> float:
    return base ** exp

square = partial(power, exp=2)
cube = partial(power, exp=3)
print(square(5), cube(2))

parse_hex = partial(int, base=16)
print(parse_hex("ff"), square.func.__name__, square.keywords)
```

```text
25 8
255 power {'exp': 2}
```

`partial` фиксирует часть аргументов и возвращает новый вызываемый объект — удобно для колбэков и `key`.

## cache и lru_cache

```python
from functools import cache, lru_cache

calls = 0

@cache
def fib(n: int) -> int:
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)

print(fib(80), calls)            # 81 calls instead of billions
print(fib.cache_info())

@lru_cache(maxsize=2)
def square(n: int) -> int:
    return n * n

for n in (1, 2, 1, 3, 1):
    square(n)
print(square.cache_info())
```

```text
23416728348467685 81
CacheInfo(hits=78, misses=81, maxsize=None, currsize=81)
CacheInfo(hits=2, misses=3, maxsize=2, currsize=2)
```

Мемоизация: результат запоминается по аргументам. `cache` — без ограничения размера, `lru_cache(maxsize=n)` хранит `n` последних. `cache_info()` показывает попадания (hits) и промахи (misses).

## operator

```python
from operator import attrgetter, itemgetter, methodcaller
from dataclasses import dataclass

rows = [{"name": "bob", "age": 25}, {"name": "ann", "age": 31}]
print(sorted(rows, key=itemgetter("age"))[0]["name"])
print(list(map(itemgetter("name", "age"), rows)))

@dataclass
class User:
    name: str
    age: int

users = [User("bob", 25), User("ann", 31)]
print([u.name for u in sorted(users, key=attrgetter("name"))])
print(list(map(methodcaller("upper"), ["a", "b"])))
```

```text
bob
[('bob', 25), ('ann', 31)]
['ann', 'bob']
['A', 'B']
```

| Функция | Эквивалент |
|---|---|
| `itemgetter("k")` | `lambda x: x["k"]` |
| `itemgetter(0, 2)` | `lambda x: (x[0], x[2])` |
| `attrgetter("a.b")` | `lambda x: x.a.b` |
| `methodcaller("m", 1)` | `lambda x: x.m(1)` |
| `operator.add`, `mul`, `neg`, … | операторы как функции |

## Функции высшего порядка

```python
from typing import Callable

def compose(*funcs: Callable) -> Callable:
    def composed(x):
        for f in reversed(funcs):       # compose(f, g)(x) == f(g(x))
            x = f(x)
        return x
    return composed

slugify = compose("-".join, str.split, str.lower, str.strip)
print(slugify("  Hello Big World "))

def make_multiplier(k: int) -> Callable[[int], int]:
    return lambda x: x * k              # a closure keeps k

triple = make_multiplier(3)
print(triple(7))
```

```text
hello-big-world
21
```

Композиция и фабрики функций строятся на **замыканиях** — функция помнит переменные окружения, в котором создана. Подробно — в [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md).

## singledispatch

```python
from functools import singledispatch

@singledispatch
def describe(value) -> str:
    return f"something: {value!r}"

@describe.register
def _(value: int) -> str:
    return f"int {value}"

@describe.register
def _(value: list) -> str:
    return f"list of {len(value)}"

print(describe(5), "|", describe([1, 2]), "|", describe(1.5))
```

```text
int 5 | list of 2 | something: 1.5
```

`functools.singledispatch` выбирает реализацию по типу первого аргумента — функциональная альтернатива цепочке `isinstance`.

## Best practices

- Включение — для построения коллекции; цикл — для побочных эффектов.
- Не более двух `for` и одного условия; иначе — цикл или вспомогательная функция.
- `key=itemgetter(...)` и `attrgetter(...)` вместо `lambda` для простого доступа.
- `cache` — только для чистых функций с хэшируемыми аргументами.
- Встроенные агрегаты (`sum`, `any`, `max`) вместо `reduce`.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)
- [18 · Производительность](../18-performance/overview.ru.md)

## Источники

- [functools](https://docs.python.org/3/library/functools.html)
- [operator](https://docs.python.org/3/library/operator.html)
- [Assignment expressions (PEP 572)](https://peps.python.org/pep-0572/)
- [Functional Programming HOWTO](https://docs.python.org/3/howto/functional.html)
