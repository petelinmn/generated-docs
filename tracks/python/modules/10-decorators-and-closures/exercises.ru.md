---
title: "Упражнения: Декораторы и замыкания"
lang: ru
track: python
kind: module
doc: exercises
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Декораторы и замыкания

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Аккумулятор

**Задача:** функция `make_averager()` возвращает замыкание, которое принимает число и возвращает среднее всех переданных чисел.

**Ожидаемый результат:** `10.0 15.0 20.0`.

<details><summary>Подсказка</summary>

Две переменные `total` и `count` и `nonlocal`.

</details>

<details><summary>Решение</summary>

```python
def make_averager():
    total = 0.0
    count = 0

    def add(value: float) -> float:
        nonlocal total, count
        total += value
        count += 1
        return total / count

    return add


avg = make_averager()
print(avg(10), avg(20), avg(30))
```

```text
10.0 15.0 20.0
```

</details>

## 2. 🟡 Ограничение частоты

**Задача:** декоратор `@limit_calls(max_calls)` разрешает функции выполниться не более `max_calls` раз, дальше поднимает `RuntimeError`; имя функции сохраняется.

**Ожидаемый результат:** `ok ok`, затем `RuntimeError: send exceeded 2 calls`, имя `send`.

<details><summary>Подсказка</summary>

Фабрика + `nonlocal calls` в обёртке.

</details>

<details><summary>Решение</summary>

```python
import functools


def limit_calls(max_calls: int):
    def decorator(func):
        calls = 0

        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            nonlocal calls
            if calls >= max_calls:
                raise RuntimeError(f"{func.__name__} exceeded {max_calls} calls")
            calls += 1
            return func(*args, **kwargs)
        return wrapper
    return decorator


@limit_calls(2)
def send() -> str:
    return "ok"


print(send(), send())
try:
    send()
except RuntimeError as e:
    print("RuntimeError:", e)
print(send.__name__)
```

```text
ok ok
RuntimeError: send exceeded 2 calls
send
```

</details>

## 3. 🟡 Валидация аргументов

**Задача:** декоратор `@validate` проверяет аргументы по аннотациям функции через `inspect.signature` и поднимает `TypeError` при несовпадении типа (только для простых классов: `int`, `str`, `float`).

**Ожидаемый результат:** `ann x3`, затем `TypeError: times must be int, got str`.

<details><summary>Подсказка</summary>

`sig.bind(*args, **kwargs)`, затем `bound.arguments`.

</details>

<details><summary>Решение</summary>

```python
import functools
import inspect


def validate(func):
    sig = inspect.signature(func)

    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        bound = sig.bind(*args, **kwargs)
        for name, value in bound.arguments.items():
            expected = sig.parameters[name].annotation
            if isinstance(expected, type) and not isinstance(value, expected):
                raise TypeError(f"{name} must be {expected.__name__}, got {type(value).__name__}")
        return func(*args, **kwargs)
    return wrapper


@validate
def repeat(name: str, times: int) -> str:
    return f"{name} x{times}"


print(repeat("ann", 3))
try:
    repeat("ann", "3")
except TypeError as e:
    print("TypeError:", e)
```

```text
ann x3
TypeError: times must be int, got str
```

</details>

## 4. 🔴 Кэш с TTL

**Задача:** декоратор `@ttl_cache(seconds, clock)` кэширует результат по аргументам и пересчитывает его после истечения времени; часы передаются параметром (для детерминированности), у обёртки есть метод `cache_clear()`.

**Ожидаемый результат:** `compute 2`, `4`, `4`, `compute 2`, `4`.

<details><summary>Подсказка</summary>

Словарь `key → (value, expires)`; ключ — `(args, tuple(sorted(kwargs.items())))`; `wrapper.cache_clear = cache.clear`.

</details>

<details><summary>Решение</summary>

```python
import functools


def ttl_cache(seconds: float, clock):
    def decorator(func):
        cache: dict = {}

        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            key = (args, tuple(sorted(kwargs.items())))
            now = clock()
            if key in cache and cache[key][1] > now:
                return cache[key][0]
            value = func(*args, **kwargs)
            cache[key] = (value, now + seconds)
            return value

        wrapper.cache_clear = cache.clear
        return wrapper
    return decorator


fake_time = [0.0]


@ttl_cache(seconds=10, clock=lambda: fake_time[0])
def square(n: int) -> int:
    print("compute", n)
    return n * n


print(square(2))
fake_time[0] = 5
print(square(2))
fake_time[0] = 11
print(square(2))
```

```text
compute 2
4
4
compute 2
4
```

</details>
