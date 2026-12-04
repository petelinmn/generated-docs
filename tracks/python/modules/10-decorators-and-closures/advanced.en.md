---
title: "Decorators and closures: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Decorators and closures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Decorators with parameters

```python
import functools


def repeat(times: int):                 # a decorator factory
    def decorator(func):
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            return [func(*args, **kwargs) for _ in range(times)]
        return wrapper
    return decorator


@repeat(times=3)                        # repeat(3) returns the real decorator
def roll() -> str:
    return "ok"


print(roll())
```

```text
['ok', 'ok', 'ok']
```

Three levels: `repeat(times)` is a factory that returns `decorator`; `decorator(func)` returns `wrapper`. `@repeat(times=3)` first calls the factory, then applies the result.

A decorator that works both with and without brackets:

```python
import functools


def retry(func=None, *, times: int = 2):
    if func is None:                    # used as @retry(times=...)
        return functools.partial(retry, times=times)

    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        for attempt in range(1, times + 1):
            try:
                return func(*args, **kwargs)
            except ValueError as e:
                print(f"  attempt {attempt} failed: {e}")
        raise RuntimeError(f"{func.__name__} failed {times} times")
    return wrapper


@retry                                  # without brackets
def a():
    raise ValueError("a")


@retry(times=3)                         # with arguments
def b():
    raise ValueError("b")


for f in (a, b):
    try:
        f()
    except RuntimeError as e:
        print(e)
```

```text
  attempt 1 failed: a
  attempt 2 failed: a
a failed 2 times
  attempt 1 failed: b
  attempt 2 failed: b
  attempt 3 failed: b
b failed 3 times
```

## Stacking decorators

```python
import functools


def tag(name):
    def decorator(func):
        @functools.wraps(func)
        def wrapper():
            print(f"  enter {name}")
            result = f"<{name}>{func()}</{name}>"
            print(f"  exit {name}")
            return result
        return wrapper
    return decorator


@tag("b")       # applied second (outermost)
@tag("i")       # applied first (closest to the function)
def text():
    return "hi"


print(text())    # text = tag("b")(tag("i")(text))
```

```text
  enter b
  enter i
  exit i
  exit b
<b><i>hi</i></b>
```

Decorators are applied **bottom up**, and on a call control passes through the wrappers **top down**. The order matters: `@cache` above `@log_calls` caches together with the logging; the other way round, it logs only cache misses.

## A class as a decorator

```python
import functools


class CountCalls:
    def __init__(self, func) -> None:
        functools.update_wrapper(self, func)
        self.func = func
        self.calls = 0

    def __call__(self, *args, **kwargs):
        self.calls += 1
        return self.func(*args, **kwargs)


@CountCalls
def ping() -> str:
    return "pong"


ping(); ping()
print(ping(), ping.calls, ping.__name__)
```

```text
pong 3 ping
```

A class with `__call__` is handy when the decorator has state and methods. `functools.update_wrapper` is the functional form of `wraps`. On class methods such a decorator needs `__get__` — see the [expert theory](expert.en.md#a-class-decorator-on-a-method).

## Class decorators

```python
REGISTRY: dict[str, type] = {}


def register(cls):
    REGISTRY[cls.__name__.lower()] = cls
    return cls                          # return the same class


def add_repr(cls):
    def __repr__(self):
        fields = ", ".join(f"{k}={v!r}" for k, v in vars(self).items())
        return f"{cls.__name__}({fields})"
    cls.__repr__ = __repr__
    return cls


@register
@add_repr
class Email:
    def __init__(self, to: str) -> None:
        self.to = to


print(REGISTRY, REGISTRY["email"]("ann@example.com"))
```

```text
{'email': <class '__main__.Email'>} Email(to='ann@example.com')
```

A class decorator receives the class and returns it (modified) or a replacement. This is how `@dataclass` works. For changing classes on inheritance there is `__init_subclass__` ([05 · OOP](../05-oop/expert.en.md)).

## Method decorators

```python
import functools


def require_role(role: str):
    def decorator(method):
        @functools.wraps(method)
        def wrapper(self, *args, **kwargs):
            if role not in self.roles:
                raise PermissionError(f"{self.name} needs {role!r} for {method.__name__}")
            return method(self, *args, **kwargs)
        return wrapper
    return decorator


class User:
    def __init__(self, name: str, roles: set[str]) -> None:
        self.name, self.roles = name, roles

    @require_role("admin")
    def delete_all(self) -> str:
        return "deleted"


print(User("ann", {"admin"}).delete_all())
try:
    User("bob", set()).delete_all()
except PermissionError as e:
    print("PermissionError:", e)
```

```text
deleted
PermissionError: bob needs 'admin' for delete_all
```

A method wrapper receives `self` as its first argument — it can be used for checks.

## Registration without a wrapper

```python
HANDLERS = {}


def on(event: str):
    def decorator(func):
        HANDLERS.setdefault(event, []).append(func)
        return func                     # register, do not wrap
    return decorator


@on("signup")
def send_welcome(user):
    return f"welcome {user}"


@on("signup")
def create_profile(user):
    return f"profile for {user}"


print([h("ann") for h in HANDLERS["signup"]])
```

```text
['welcome ann', 'profile for ann']
```

A decorator does not have to wrap: it can record the function in a registry and return it unchanged. This is how Flask/FastAPI routes, `atexit.register`, `functools.singledispatch.register` work.

## Decorators for async functions

```python
import asyncio
import functools
import inspect


def timed(func):
    if inspect.iscoroutinefunction(func):
        @functools.wraps(func)
        async def async_wrapper(*args, **kwargs):
            result = await func(*args, **kwargs)     # await inside the wrapper
            print(f"{func.__name__}: async done")
            return result
        return async_wrapper

    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        result = func(*args, **kwargs)
        print(f"{func.__name__}: sync done")
        return result
    return wrapper


@timed
async def fetch() -> int:
    await asyncio.sleep(0)
    return 42


@timed
def compute() -> int:
    return 7


print(asyncio.run(fetch()), compute())
```

```text
fetch: async done
compute: sync done
42 7
```

A synchronous wrapper around a coroutine returns the coroutine without awaiting it: timing or `try/except` will not work. For `async def` the wrapper must also be `async def` and `await` ([14 · Asyncio](../14-asyncio/overview.en.md)).

## ContextDecorator

```python
from contextlib import ContextDecorator


class traced(ContextDecorator):
    def __enter__(self):
        print("  start")
        return self

    def __exit__(self, *exc):
        print("  stop")
        return False


@traced()                       # the same object works as a decorator...
def work():
    print("  working")


work()
with traced():                  # ...and as a context manager
    print("  block")
```

```text
  start
  working
  stop
  start
  block
  stop
```

`contextlib.ContextDecorator` lets one object be both a context manager and a decorator.

## Typing decorators

```python
import functools
from collections.abc import Callable


def log_calls[**P, R](func: Callable[P, R]) -> Callable[P, R]:
    @functools.wraps(func)
    def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
        return func(*args, **kwargs)
    return wrapper
```

`ParamSpec` (`**P`) keeps the signature: after decorating, mypy keeps checking the arguments. In detail — [09 · Type hints](../09-type-hints/expert.en.md#paramspec-and-decorators).

## Best practices

- Always `functools.wraps`; the wrapper has `*args, **kwargs` and `return`.
- A decorator does one thing; composition is done by stacking.
- Parameters are keyword-only (`*, times=3`): more readable and easier to extend.
- Do not hide essential business logic in a decorator.
- For retries, timeouts and rate limiting take ready-made libraries (tenacity).

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [09 · Type hints](../09-type-hints/advanced.en.md)
- [12 · Testing with pytest](../12-testing-pytest/overview.en.md) — fixtures and `parametrize` are decorators too

## Sources

- [PEP 318: Decorators for Functions and Methods](https://peps.python.org/pep-0318/)
- [PEP 3129: Class Decorators](https://peps.python.org/pep-3129/)
- [functools.update_wrapper](https://docs.python.org/3/library/functools.html#functools.update_wrapper)
- [contextlib.ContextDecorator](https://docs.python.org/3/library/contextlib.html#contextlib.ContextDecorator)
- [inspect.iscoroutinefunction](https://docs.python.org/3/library/inspect.html#inspect.iscoroutinefunction)
