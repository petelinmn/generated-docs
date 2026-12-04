---
title: "Декораторы и замыкания: продвинутая теория"
lang: ru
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

# Декораторы и замыкания: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Декораторы с параметрами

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

Три уровня: `repeat(times)` — фабрика, возвращает `decorator`; `decorator(func)` возвращает `wrapper`. `@repeat(times=3)` сначала вызывает фабрику, затем применяет результат.

Декоратор, который работает и со скобками, и без:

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

## Стек декораторов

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

Декораторы применяются **снизу вверх**, а при вызове управление проходит обёртки **сверху вниз**. Порядок важен: `@cache` над `@log_calls` кэширует вместе с логированием, наоборот — логирует только промахи кэша.

## Класс как декоратор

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

Класс с `__call__` удобен, когда у декоратора есть состояние и методы. `functools.update_wrapper` — функциональная форма `wraps`. На методах классов такой декоратор требует `__get__` — см. [экспертную теорию](expert.ru.md#класс-декоратор-на-методе).

## Декораторы классов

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

Декоратор класса получает класс и возвращает его (изменённым) или замену. Так работает `@dataclass`. Для изменения классов при наследовании есть `__init_subclass__` ([05 · ООП](../05-oop/expert.ru.md)).

## Декораторы методов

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

Обёртка метода получает `self` первым аргументом — его можно использовать для проверок.

## Регистрация без обёртки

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

Декоратор не обязан оборачивать: он может записать функцию в реестр и вернуть её без изменений. Так устроены маршруты Flask/FastAPI, `atexit.register`, `functools.singledispatch.register`.

## Декораторы для async-функций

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

Синхронная обёртка вокруг корутины вернёт корутину, не дождавшись её: замер времени или `try/except` не сработают. Для `async def` обёртка тоже должна быть `async def` и делать `await` ([14 · Asyncio](../14-asyncio/overview.ru.md)).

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

`contextlib.ContextDecorator` позволяет одному объекту быть и контекстным менеджером, и декоратором.

## Типизация декораторов

```python
import functools
from collections.abc import Callable


def log_calls[**P, R](func: Callable[P, R]) -> Callable[P, R]:
    @functools.wraps(func)
    def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
        return func(*args, **kwargs)
    return wrapper
```

`ParamSpec` (`**P`) сохраняет сигнатуру: после декорирования mypy продолжает проверять аргументы. Подробно — [09 · Аннотации типов](../09-type-hints/expert.ru.md#paramspec-и-декораторы).

## Best practices

- Всегда `functools.wraps`; обёртка — `*args, **kwargs` и `return`.
- Декоратор делает одну вещь; композиция — стеком.
- Параметры — только именованные (`*, times=3`): читаемее и проще расширять.
- Не скрывайте декоратором существенную бизнес-логику.
- Для повторов, тайм-аутов и ограничения частоты берите готовые библиотеки (tenacity).

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [09 · Аннотации типов](../09-type-hints/advanced.ru.md)
- [12 · Тестирование с pytest](../12-testing-pytest/overview.ru.md) — фикстуры и `parametrize` тоже декораторы

## Источники

- [PEP 318: Decorators for Functions and Methods](https://peps.python.org/pep-0318/)
- [PEP 3129: Class Decorators](https://peps.python.org/pep-3129/)
- [functools.update_wrapper](https://docs.python.org/3/library/functools.html#functools.update_wrapper)
- [contextlib.ContextDecorator](https://docs.python.org/3/library/contextlib.html#contextlib.ContextDecorator)
- [inspect.iscoroutinefunction](https://docs.python.org/3/library/inspect.html#inspect.iscoroutinefunction)
