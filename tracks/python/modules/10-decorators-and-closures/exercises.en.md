---
title: "Exercises: Decorators and closures"
lang: en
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

# Exercises: Decorators and closures

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 An accumulator

**Task:** a function `make_averager()` returns a closure that takes a number and returns the average of all numbers passed so far.

**Expected result:** `10.0 15.0 20.0`.

<details><summary>Hint</summary>

Two variables `total` and `count` and `nonlocal`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Rate limiting

**Task:** a decorator `@limit_calls(max_calls)` lets the function run at most `max_calls` times, after that it raises `RuntimeError`; the function name is kept.

**Expected result:** `ok ok`, then `RuntimeError: send exceeded 2 calls`, the name `send`.

<details><summary>Hint</summary>

A factory + `nonlocal calls` in the wrapper.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Argument validation

**Task:** a decorator `@validate` checks the arguments against the function's annotations using `inspect.signature` and raises `TypeError` on a type mismatch (only for simple classes: `int`, `str`, `float`).

**Expected result:** `ann x3`, then `TypeError: times must be int, got str`.

<details><summary>Hint</summary>

`sig.bind(*args, **kwargs)`, then `bound.arguments`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 A TTL cache

**Task:** a decorator `@ttl_cache(seconds, clock)` caches the result by arguments and recomputes it after expiry; the clock is passed as a parameter (for determinism), the wrapper has a `cache_clear()` method.

**Expected result:** `compute 2`, `4`, `4`, `compute 2`, `4`.

<details><summary>Hint</summary>

A dict `key → (value, expires)`; the key is `(args, tuple(sorted(kwargs.items())))`; `wrapper.cache_clear = cache.clear`.

</details>

<details><summary>Solution</summary>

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
