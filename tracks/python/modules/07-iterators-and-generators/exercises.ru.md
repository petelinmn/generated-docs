---
title: "Упражнения: Итераторы и генераторы"
lang: ru
track: python
kind: module
doc: exercises
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Итераторы и генераторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Генератор Фибоначчи

**Задача:** бесконечный генератор `fib()` и вывод первых 10 чисел через `itertools.islice`.

**Ожидаемый результат:** `[0, 1, 1, 2, 3, 5, 8, 13, 21, 34]`.

<details><summary>Подсказка</summary>

`while True: yield a; a, b = b, a + b`.

</details>

<details><summary>Решение</summary>

```python
import itertools as it


def fib():
    a, b = 0, 1
    while True:
        yield a
        a, b = b, a + b


print(list(it.islice(fib(), 10)))
```

```text
[0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
```

</details>

## 2. 🟡 Скользящее окно

**Задача:** генератор `window(iterable, n)` выдаёт кортежи из `n` подряд идущих элементов любого итерируемого объекта (в том числе генератора), не загружая его в память; посчитайте скользящее среднее по 3.

**Ожидаемый результат:** `[(1, 2, 3), (2, 3, 4), (3, 4, 5)]` и `[2.0, 3.0, 4.0]`.

<details><summary>Подсказка</summary>

`collections.deque(maxlen=n)`.

</details>

<details><summary>Решение</summary>

```python
from collections import deque


def window(iterable, n: int):
    buf = deque(maxlen=n)
    for item in iterable:
        buf.append(item)
        if len(buf) == n:
            yield tuple(buf)


print(list(window(range(1, 6), 3)))
print([sum(w) / len(w) for w in window((x for x in range(1, 6)), 3)])
```

```text
[(1, 2, 3), (2, 3, 4), (3, 4, 5)]
[2.0, 3.0, 4.0]
```

</details>

## 3. 🟡 Итерируемая коллекция

**Задача:** класс `Playlist` с методом `add(title, seconds)`; обход даёт названия, `reversed()` работает, и коллекцию можно обойти дважды.

**Ожидаемый результат:** `['intro', 'song', 'outro']`, `['outro', 'song', 'intro']`, `3`.

<details><summary>Подсказка</summary>

`__iter__` и `__reversed__` как генераторы.

</details>

<details><summary>Решение</summary>

```python
class Playlist:
    def __init__(self) -> None:
        self._items: list[tuple[str, int]] = []

    def add(self, title: str, seconds: int) -> None:
        self._items.append((title, seconds))

    def __iter__(self):
        for title, _ in self._items:
            yield title

    def __reversed__(self):
        for title, _ in reversed(self._items):
            yield title


p = Playlist()
for t, s in (("intro", 30), ("song", 200), ("outro", 40)):
    p.add(t, s)
print(list(p))
print(list(reversed(p)))
print(sum(1 for _ in p))
```

```text
['intro', 'song', 'outro']
['outro', 'song', 'intro']
3
```

</details>

## 4. 🔴 Конвейер для логов

**Задача:** конвейер генераторов: чтение строк → разбор `LEVEL message` → фильтр по уровню → пачки по 2 через `itertools.batched`; пустые строки пропускаются.

**Ожидаемый результат:** `[('disk full', 'net down'), ('oom',)]`.

<details><summary>Подсказка</summary>

Каждый этап принимает итератор и возвращает генератор.

</details>

<details><summary>Решение</summary>

```python
import itertools as it

LOG = """
INFO started
ERROR disk full

ERROR net down
INFO ok
ERROR oom
"""


def lines(text):
    for line in text.splitlines():
        if line.strip():
            yield line


def parse(lines):
    for line in lines:
        level, message = line.split(" ", 1)
        yield level, message


def at_level(records, level):
    return (msg for lvl, msg in records if lvl == level)


print(list(it.batched(at_level(parse(lines(LOG)), "ERROR"), 2)))
```

```text
[('disk full', 'net down'), ('oom',)]
```

</details>
