---
title: "Исключения и контекстные менеджеры: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Исключения и контекстные менеджеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Цепочки исключений

Когда одно исключение вызвано другим, сохраняйте причину через `raise … from e`:

```python
class ConfigError(Exception):
    pass


def read_port(raw: str) -> int:
    try:
        return int(raw)
    except ValueError as e:
        raise ConfigError(f"invalid port {raw!r}") from e


try:
    read_port("80a")
except ConfigError as e:
    print(repr(e))
    print("cause:", repr(e.__cause__))
```

```text
ConfigError("invalid port '80a'")
cause: ValueError("invalid literal for int() with base 10: '80a'")
```

В traceback видны оба исключения и связь между ними:

```python
def read_port(raw: str) -> int:
    try:
        return int(raw)
    except ValueError as e:
        raise LookupError(f"invalid port {raw!r}") from e


read_port("80a")
```

```text
Traceback (most recent call last):
  File "snippet.py", line 3, in read_port
    return int(raw)
ValueError: invalid literal for int() with base 10: '80a'

The above exception was the direct cause of the following exception:

Traceback (most recent call last):
  File "snippet.py", line 8, in <module>
    read_port("80a")
    ~~~~~~~~~^^^^^^^
  File "snippet.py", line 5, in read_port
    raise LookupError(f"invalid port {raw!r}") from e
LookupError: invalid port '80a'
```

Если новое исключение возникло **во время обработки** другого без `from`, Python связывает их неявно — это обычно признак ошибки в обработчике:

```python
try:
    {}["missing"]
except KeyError:
    print(undefined_name)       # a bug inside the handler
```

```text
Traceback (most recent call last):
  File "snippet.py", line 2, in <module>
    {}["missing"]
    ~~^^^^^^^^^^^
KeyError: 'missing'

During handling of the above exception, another exception occurred:

Traceback (most recent call last):
  File "snippet.py", line 4, in <module>
    print(undefined_name)       # a bug inside the handler
          ^^^^^^^^^^^^^^
NameError: name 'undefined_name' is not defined
```

`from None` скрывает внутреннюю причину, когда она — деталь реализации:

```python
def get_user(users: dict, uid: int) -> str:
    try:
        return users[uid]
    except KeyError:
        raise LookupError(f"user {uid} not found") from None   # hide the internal KeyError


try:
    get_user({}, 7)
except LookupError as e:
    print(repr(e), e.__cause__, e.__suppress_context__)
```

```text
LookupError('user 7 not found') None True
```

| Форма | `__cause__` | Текст в traceback |
|---|---|---|
| `raise X from e` | `e` | The above exception was the direct cause of the following exception |
| `raise X` внутри `except` | `None` (`__context__ = e`) | During handling of the above exception, another exception occurred |
| `raise X from None` | `None`, контекст скрыт | только `X` |

## Повторный raise и логирование

```python
import logging
import sys

logging.basicConfig(stream=sys.stdout, format="%(levelname)s %(message)s")
log = logging.getLogger("app")


def process(item: str) -> int:
    try:
        return int(item)
    except ValueError:
        log.error("cannot process %r", item)
        raise                    # re-raise the same exception with its traceback


try:
    process("x")
except ValueError as e:
    print("caller got:", e)
```

```text
ERROR cannot process 'x'
caller got: invalid literal for int() with base 10: 'x'
```

Голый `raise` пробрасывает то же исключение с исходным traceback. Правило: либо обработайте исключение, либо залогируйте и пробросьте — но не логируйте одно и то же на каждом уровне. Для полного traceback в логе — `log.exception(...)` внутри `except`.

## add_note

Python 3.11+ позволяет добавить к исключению пояснения, не меняя его тип:

```python
rows = ["1,ann", "2,bob", "x,eve"]
try:
    for n, row in enumerate(rows, start=1):
        try:
            uid, name = row.split(",")
            int(uid)
        except ValueError as e:
            e.add_note(f"while parsing row {n}: {row!r}")
            raise
except ValueError as e:
    print(e)
    print(e.__notes__)
```

```text
invalid literal for int() with base 10: 'x'
["while parsing row 3: 'x,eve'"]
```

```python
try:
    int("x")
except ValueError as e:
    e.add_note("while parsing row 3: 'x,eve'")
    raise
```

```text
Traceback (most recent call last):
  File "snippet.py", line 2, in <module>
    int("x")
    ~~~^^^^^
ValueError: invalid literal for int() with base 10: 'x'
while parsing row 3: 'x,eve'
```

Заметки печатаются в конце traceback — удобно для контекста: номер строки файла, идентификатор запроса.

## ExceptionGroup и except*

Иногда ошибок несколько сразу: проверка всех полей формы, параллельные задачи ([14 · Asyncio](../14-asyncio/overview.ru.md) — `TaskGroup`):

```python
def validate(user: dict) -> None:
    errors = []
    if not user.get("name"):
        errors.append(ValueError("name is empty"))
    if user.get("age", 0) < 0:
        errors.append(ValueError("age is negative"))
    if "@" not in user.get("email", ""):
        errors.append(TypeError("email is not an email"))
    if errors:
        raise ExceptionGroup("invalid user", errors)


try:
    validate({"name": "", "age": -1, "email": "ann"})
except* ValueError as eg:
    print("values:", [str(e) for e in eg.exceptions])
except* TypeError as eg:
    print("types:", [str(e) for e in eg.exceptions])
```

```text
values: ['name is empty', 'age is negative']
types: ['email is not an email']
```

```python
raise ExceptionGroup("invalid user", [ValueError("name is empty"), TypeError("email is not an email")])
```

```text
  + Exception Group Traceback (most recent call last):
  |   File "snippet.py", line 1, in <module>
  |     raise ExceptionGroup("invalid user", [ValueError("name is empty"), TypeError("email is not an email")])
  | ExceptionGroup: invalid user (2 sub-exceptions)
  +-+---------------- 1 ----------------
    | ValueError: name is empty
    +---------------- 2 ----------------
    | TypeError: email is not an email
    +------------------------------------
```

- `ExceptionGroup(msg, [исключения])` — исключение, содержащее список исключений.
- `except* T` получает подгруппу с исключениями типа `T`; несколько `except*` могут сработать для одной группы.
- Необработанная часть группы распространяется дальше.

## Свой контекстный менеджер

Класс с `__enter__` и `__exit__`:

```python
import time


class Timer:
    def __init__(self, label: str) -> None:
        self.label = label

    def __enter__(self) -> "Timer":
        self.start = time.perf_counter()
        return self                     # bound to the name after "as"

    def __exit__(self, exc_type, exc, tb) -> bool:
        self.elapsed = time.perf_counter() - self.start
        status = "failed" if exc_type else "ok"
        print(f"{self.label}: {status}, {exc_type.__name__ if exc_type else '-'}")
        return False                    # do not suppress the exception


with Timer("sum") as t:
    total = sum(range(1000))
print(total, t.elapsed >= 0)

try:
    with Timer("div"):
        1 / 0
except ZeroDivisionError:
    print("the exception went through")
```

```text
sum: ok, -
499500 True
div: failed, ZeroDivisionError
the exception went through
```

`__exit__(exc_type, exc, tb)` получает информацию об исключении (или три `None`). Возврат истинного значения **подавляет** исключение:

```python
class IgnoreKeyError:
    def __enter__(self):
        return self

    def __exit__(self, exc_type, exc, tb) -> bool:
        return exc_type is KeyError     # True means: the exception is handled


with IgnoreKeyError():
    {}["x"]
    print("not reached")
print("after the block")
```

```text
after the block
```

Подавляйте только то, что действительно обработали, — иначе ошибки исчезнут.

## contextmanager

Менеджер из генератора: код до `yield` — вход, после — выход:

```python
import os
from contextlib import contextmanager


@contextmanager
def env(**values: str):
    """Temporarily set environment variables."""
    old = {k: os.environ.get(k) for k in values}
    os.environ.update(values)
    try:
        yield
    finally:                            # restore even if the block failed
        for k, v in old.items():
            if v is None:
                os.environ.pop(k, None)
            else:
                os.environ[k] = v


with env(APP_MODE="test"):
    print("inside:", os.environ["APP_MODE"])
print("after:", os.environ.get("APP_MODE"))
```

```text
inside: test
after: None
```

`try/finally` вокруг `yield` обязателен: без него при исключении в блоке код восстановления не выполнится.

## Полезное из contextlib

```python
import io
from contextlib import ExitStack, nullcontext, redirect_stdout, suppress
from pathlib import Path

with suppress(FileNotFoundError):       # ignore one specific error
    Path("no-such-file.txt").unlink()
print("suppress: ok")

buf = io.StringIO()
with redirect_stdout(buf):
    print("captured")
print("redirect_stdout:", buf.getvalue().strip())

names = ["a.txt", "b.txt", "c.txt"]
with ExitStack() as stack:              # a dynamic number of context managers
    files = [stack.enter_context(open(n, "w", encoding="utf-8")) for n in names]
    for f in files:
        f.write(f.name)
print("ExitStack closed all:", all(f.closed for f in files))

def process(lock=None):
    with lock or nullcontext():         # a "do nothing" manager
        return "processed"
print("nullcontext:", process())
```

```text
suppress: ok
redirect_stdout: captured
ExitStack closed all: True
nullcontext: processed
```

| Инструмент | Назначение |
|---|---|
| `suppress(*exc)` | игнорировать указанные исключения |
| `redirect_stdout`, `redirect_stderr` | перенаправить вывод |
| `ExitStack` | переменное число менеджеров, закрываются в обратном порядке |
| `nullcontext(value)` | менеджер, который ничего не делает |
| `closing(obj)` | вызвать `obj.close()` на выходе |
| `chdir(path)` | временно сменить текущий каталог (3.11+) |
| `asynccontextmanager`, `AsyncExitStack` | асинхронные версии |

## Best practices

- Ловите узко и как можно ближе к месту, где можете что-то сделать.
- Своя иерархия исключений в библиотеке; наружу — только свои типы, причина — через `from`.
- Ресурсы — только через `with`; свои ресурсы — с `__enter__`/`__exit__` или `@contextmanager`.
- Логируйте с traceback (`log.exception`) один раз — там, где обрабатываете.
- `add_note` для контекста вместо оборачивания в новое исключение.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [14 · Asyncio](../14-asyncio/overview.ru.md) — `TaskGroup` и группы исключений
- Рецепт: настройка логирования

## Источники

- [Python Tutorial: Exception chaining](https://docs.python.org/3/tutorial/errors.html#exception-chaining)
- [Python Tutorial: Raising and handling multiple unrelated exceptions](https://docs.python.org/3/tutorial/errors.html#raising-and-handling-multiple-unrelated-exceptions)
- [PEP 654: Exception Groups and except*](https://peps.python.org/pep-0654/)
- [PEP 678: Enriching exceptions with notes](https://peps.python.org/pep-0678/)
- [contextlib](https://docs.python.org/3/library/contextlib.html)
- [With statement context managers](https://docs.python.org/3/reference/datamodel.html#context-managers)
