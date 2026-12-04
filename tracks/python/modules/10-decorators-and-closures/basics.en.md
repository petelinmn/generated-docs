---
title: "Decorators and closures: basics"
lang: en
track: python
kind: module
doc: basics
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Decorators and closures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [08 · Comprehensions and functional style](../08-comprehensions-and-functional/basics.en.md#functions-as-values): functions are ordinary values. The examples were run on Python 3.15.2.

## LEGB scopes

```python
x = "global"


def outer():
    x = "enclosing"

    def inner():
        x = "local"
        print("inner:", x)

    inner()
    print("outer:", x)


outer()
print("module:", x, "| builtin:", len)
```

```text
inner: local
outer: enclosing
module: global | builtin: <built-in function len>
```

A name is looked up in order: **L**ocal (the current function) → **E**nclosing (the enclosing functions) → **G**lobal (the module) → **B**uilt-in (`len`, `print`). An assignment inside a function creates a local name and does not change the outer one.

## Closures

```python
def make_counter():
    count = 0

    def increment() -> int:
        nonlocal count          # rebind the enclosing variable
        count += 1
        return count

    return increment


a = make_counter()
b = make_counter()
print(a(), a(), a(), b())       # each closure has its own count
print(a.__closure__[0].cell_contents)
```

```text
1 2 3 1
3
```

`increment` outlived the call of `make_counter` and remembers its `count`. Each call of `make_counter` has its own cell. `nonlocal` is needed because `count += 1` is a rebinding. Without it Python considers `count` local:

```python
def make_counter():
    count = 0

    def increment():
        count += 1              # assignment makes count local to increment
        return count

    return increment


make_counter()()
```

```text
Traceback (most recent call last):
  File "snippet.py", line 11, in <module>
    make_counter()()
    ~~~~~~~~~~~~~~^^
  File "snippet.py", line 5, in increment
    count += 1              # assignment makes count local to increment
    ^^^^^
UnboundLocalError: cannot access local variable 'count' where it is not associated with a value
```

To mutate an object (rather than a name) `nonlocal` is not needed:

```python
def make_appender():
    items = []                  # shared by all calls of the same closure

    def append(x):
        items.append(x)         # mutation does not need nonlocal
        return items

    return append


add = make_appender()
add(1)
print(add(2))
```

```text
[1, 2]
```

## A simple decorator

```python
import time


def timed(func):
    def wrapper(*args, **kwargs):
        start = time.perf_counter()
        result = func(*args, **kwargs)
        elapsed = time.perf_counter() - start
        print(f"{func.__name__} took {'<1s' if elapsed < 1 else 'long'}")
        return result
    return wrapper


@timed                          # the same as: slow_sum = timed(slow_sum)
def slow_sum(n: int) -> int:
    return sum(range(n))


print(slow_sum(1000))
```

```text
slow_sum took <1s
499500
```

A decorator is a function `func → wrapper`. `@timed` above `def` is the same as `slow_sum = timed(slow_sum)`. The wrapper takes `*args, **kwargs` to fit any signature and returns the result of the original function.

## functools.wraps

```python
import functools


def plain(func):
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


def proper(func):
    @functools.wraps(func)      # copies __name__, __doc__, __wrapped__ ...
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


@plain
def a():
    """Docs of a."""


@proper
def b():
    """Docs of b."""


print(a.__name__, a.__doc__)
print(b.__name__, b.__doc__, b.__wrapped__.__name__)
```

```text
wrapper None
b Docs of b. b
```

Without `wraps` the function "loses" its name and documentation — logs, tracebacks and `help()` show `wrapper`. Always use `@functools.wraps(func)`.

A typical decorator in full:

```python
import functools


def log_calls(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        parts = [repr(a) for a in args] + [f"{k}={v!r}" for k, v in kwargs.items()]
        print(f"-> {func.__name__}({', '.join(parts)})")
        result = func(*args, **kwargs)
        print(f"<- {func.__name__} = {result!r}")
        return result
    return wrapper


@log_calls
def greet(name: str, punctuation: str = "!") -> str:
    return f"Hello, {name}{punctuation}"


greet("Ann", punctuation="?")
```

```text
-> greet('Ann', punctuation='?')
<- greet = 'Hello, Ann?'
```

## Built-in decorators

```python
from dataclasses import dataclass
from functools import cache


@dataclass(frozen=True)
class Point:
    x: float
    y: float

    @property
    def norm(self) -> float:
        return (self.x ** 2 + self.y ** 2) ** 0.5

    @classmethod
    def origin(cls) -> "Point":
        return cls(0, 0)

    @staticmethod
    def parse(text: str) -> "Point":
        x, y = map(float, text.split(","))
        return Point(x, y)


@cache
def fib(n: int) -> int:
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(Point.parse("3,4").norm, Point.origin(), fib(50))
```

```text
5.0 Point(x=0, y=0) 12586269025
```

| Decorator | What it does |
|---|---|
| `@property` | a method as an attribute ([05 · OOP](../05-oop/basics.en.md)) |
| `@classmethod`, `@staticmethod` | a class method, a static method |
| `@dataclass` | generates `__init__`, `__repr__`, `__eq__` |
| `@functools.cache`, `@lru_cache` | memoization ([08](../08-comprehensions-and-functional/advanced.en.md#cache-and-lru_cache)) |
| `@functools.wraps` | wrapper metadata |
| `@contextlib.contextmanager` | a context manager from a generator |
| `@abc.abstractmethod`, `@typing.override` | an abstract method, an override |

## Common mistakes

- Forgetting `return result` in the wrapper — the function starts returning `None`.
- Forgetting `functools.wraps`.
- Mixing up `@decorator()` and `@decorator`: parameters require brackets.
- Expecting the decorator code to run on every call: it runs at definition time, and on a call only the wrapper runs.

## Related materials

- [Advanced theory](advanced.en.md): parameters, classes, async, typing
- [JavaScript: closures](../../../javascript/modules/10-closures-and-functional/basics.en.md)

## Sources

- [Python Tutorial: Scopes and Namespaces](https://docs.python.org/3/tutorial/classes.html#python-scopes-and-namespaces)
- [The nonlocal statement](https://docs.python.org/3/reference/simple_stmts.html#the-nonlocal-statement)
- [Glossary: decorator](https://docs.python.org/3/glossary.html#term-decorator)
- [Function definitions (decorators)](https://docs.python.org/3/reference/compound_stmts.html#function-definitions)
- [functools.wraps](https://docs.python.org/3/library/functools.html#functools.wraps)
