---
title: "Упражнения: Аннотации типов"
lang: ru
track: python
kind: module
doc: exercises
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Упражнения: Аннотации типов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Аннотировать функции

**Задача:** добавьте аннотации к функциям `parse_csv_line` и `average` так, чтобы `mypy --strict` не выдавал ошибок, а пустой список давал `None`.

**Ожидаемый результат:** `[1.5, 2.0, 3.5]` и `2.3333333333333335`, `None`.

<details><summary>Подсказка</summary>

`list[float]`, `float | None`.

</details>

<details><summary>Решение</summary>

```python
def parse_csv_line(line: str, sep: str = ",") -> list[float]:
    return [float(x) for x in line.split(sep)]


def average(values: list[float]) -> float | None:
    if not values:
        return None
    return sum(values) / len(values)


nums = parse_csv_line("1.5,2.0,3.5")
print(nums)
print(average(nums), average([]))
```

```text
[1.5, 2.0, 3.5]
2.3333333333333335 None
```

</details>

## 2. 🟡 Протокол

**Задача:** протокол `HasArea` с методом `area() -> float`; классы `Circle` и `Rect` без наследования; функция `total_area` принимает любой `Iterable[HasArea]`.

**Ожидаемый результат:** `15.14`.

<details><summary>Подсказка</summary>

`class HasArea(Protocol): def area(self) -> float: ...`.

</details>

<details><summary>Решение</summary>

```python
import math
from collections.abc import Iterable
from typing import Protocol


class HasArea(Protocol):
    def area(self) -> float: ...


class Circle:
    def __init__(self, r: float) -> None:
        self.r = r

    def area(self) -> float:
        return math.pi * self.r ** 2


class Rect:
    def __init__(self, w: float, h: float) -> None:
        self.w, self.h = w, h

    def area(self) -> float:
        return self.w * self.h


def total_area(shapes: Iterable[HasArea]) -> float:
    return sum(s.area() for s in shapes)


print(round(total_area([Circle(1), Rect(3, 4)]), 2))
```

```text
15.14
```

</details>

## 3. 🟡 Обобщённый кэш

**Задача:** обобщённый класс `TTLCache[K, V]` с методами `set(key, value)` и `get(key) -> V | None`; время передаётся явно (параметр `now`), запись устаревает через `ttl` секунд.

**Ожидаемый результат:** `ann`, затем `None`.

<details><summary>Подсказка</summary>

`class TTLCache[K, V]:` и `dict[K, tuple[V, float]]`.

</details>

<details><summary>Решение</summary>

```python
class TTLCache[K, V]:
    def __init__(self, ttl: float) -> None:
        self.ttl = ttl
        self._data: dict[K, tuple[V, float]] = {}

    def set(self, key: K, value: V, now: float) -> None:
        self._data[key] = (value, now + self.ttl)

    def get(self, key: K, now: float) -> V | None:
        item = self._data.get(key)
        if item is None or item[1] <= now:
            self._data.pop(key, None)
            return None
        return item[0]


cache = TTLCache[int, str](ttl=10)
cache.set(1, "ann", now=0)
print(cache.get(1, now=5))
print(cache.get(1, now=10))
```

```text
ann
None
```

</details>

## 4. 🔴 Типизированный декоратор

**Задача:** декоратор `retry(times)` с `ParamSpec`, сохраняющий сигнатуру функции; повторяет вызов при `ValueError`.

**Ожидаемый результат:** `attempt 1`, `attempt 2`, `attempt 3`, `ok`.

<details><summary>Подсказка</summary>

`def retry(times: int) -> Callable[[Callable[P, R]], Callable[P, R]]`.

</details>

<details><summary>Решение</summary>

```python
import functools
from collections.abc import Callable


def retry[**P, R](times: int) -> Callable[[Callable[P, R]], Callable[P, R]]:
    def decorator(fn: Callable[P, R]) -> Callable[P, R]:
        @functools.wraps(fn)
        def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
            for _ in range(times - 1):
                try:
                    return fn(*args, **kwargs)
                except ValueError:
                    pass
            return fn(*args, **kwargs)
        return wrapper
    return decorator


calls = 0


@retry(times=3)
def flaky(name: str) -> str:
    global calls
    calls += 1
    print(f"attempt {calls}")
    if calls < 3:
        raise ValueError("not yet")
    return "ok"


print(flaky("x"))
```

```text
attempt 1
attempt 2
attempt 3
ok
```

</details>
