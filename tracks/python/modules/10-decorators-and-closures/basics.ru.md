---
title: "Декораторы и замыкания: базовая теория"
lang: ru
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

# Декораторы и замыкания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/basics.ru.md#функции-как-значения): функции — обычные значения. Примеры запускались на Python 3.15.2.

## Области видимости LEGB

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

Имя ищется по порядку: **L**ocal (текущая функция) → **E**nclosing (объемлющие функции) → **G**lobal (модуль) → **B**uilt-in (`len`, `print`). Присваивание внутри функции создаёт локальное имя и не меняет внешнее.

## Замыкания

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

`increment` пережила вызов `make_counter` и помнит свою `count`. У каждого вызова `make_counter` — своя ячейка. `nonlocal` нужен, потому что `count += 1` — переприсваивание. Без него Python считает `count` локальной:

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

Для изменения объекта (а не имени) `nonlocal` не нужен:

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

## Простой декоратор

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

Декоратор — функция `func → wrapper`. `@timed` над `def` — то же, что `slow_sum = timed(slow_sum)`. Обёртка принимает `*args, **kwargs`, чтобы подходить к любой сигнатуре, и возвращает результат исходной функции.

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

Без `wraps` функция «теряет» имя и документацию — в логах, traceback и `help()` видна `wrapper`. Всегда используйте `@functools.wraps(func)`.

Типичный декоратор целиком:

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

## Встроенные декораторы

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

| Декоратор | Что делает |
|---|---|
| `@property` | метод как атрибут ([05 · ООП](../05-oop/basics.ru.md)) |
| `@classmethod`, `@staticmethod` | метод класса, статический метод |
| `@dataclass` | генерирует `__init__`, `__repr__`, `__eq__` |
| `@functools.cache`, `@lru_cache` | мемоизация ([08](../08-comprehensions-and-functional/advanced.ru.md#cache-и-lru_cache)) |
| `@functools.wraps` | метаданные обёртки |
| `@contextlib.contextmanager` | контекстный менеджер из генератора |
| `@abc.abstractmethod`, `@typing.override` | абстрактный метод, переопределение |

## Частые ошибки

- Забыть `return result` в обёртке — функция начинает возвращать `None`.
- Забыть `functools.wraps`.
- `@decorator()` и `@decorator` перепутаны: с параметрами нужны скобки.
- Ожидать, что код декоратора выполняется при каждом вызове: он выполняется при определении, а при вызове — только обёртка.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): параметры, классы, async, типизация
- [JavaScript: замыкания](../../../javascript/modules/10-closures-and-functional/basics.ru.md)

## Источники

- [Python Tutorial: Scopes and Namespaces](https://docs.python.org/3/tutorial/classes.html#python-scopes-and-namespaces)
- [The nonlocal statement](https://docs.python.org/3/reference/simple_stmts.html#the-nonlocal-statement)
- [Glossary: decorator](https://docs.python.org/3/glossary.html#term-decorator)
- [Function definitions (decorators)](https://docs.python.org/3/reference/compound_stmts.html#function-definitions)
- [functools.wraps](https://docs.python.org/3/library/functools.html#functools.wraps)
