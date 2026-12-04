---
title: "Exceptions and context managers: basics"
lang: en
track: python
kind: module
doc: basics
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exceptions and context managers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [05 · OOP](../05-oop/basics.en.md) — exceptions are classes. All examples were run on Python 3.15.2.

## try/except/else/finally

```python
def parse_age(text: str) -> int:
    try:
        age = int(text)
    except ValueError:
        print(f"  not a number: {text!r}")
        return -1
    else:                       # runs only if there was no exception
        print(f"  parsed {age}")
        return age
    finally:                    # always runs: success, exception or return
        print("  done")


for s in ("42", "abc"):
    print(s, "->", parse_age(s))
```

```text
  parsed 42
  done
42 -> 42
  not a number: 'abc'
  done
abc -> -1
```

| Block | When it runs |
|---|---|
| `try` | always, until the first exception |
| `except T` | if an exception of type `T` or its subclass occurred in `try` |
| `else` | if there was no exception in `try` |
| `finally` | always — even after a `return` in `try` or `except` |

`finally` ran even after `return`: the function first remembers the result, then runs `finally`.

## Several types

```python
def safe_div(a, b):
    try:
        return a / b
    except ZeroDivisionError:
        return float("inf")
    except (TypeError, ValueError) as e:
        return f"bad input: {type(e).__name__}: {e}"


print(safe_div(1, 2), safe_div(1, 0))
print(safe_div("1", 2))
```

```text
0.5 inf
bad input: TypeError: unsupported operand type(s) for /: 'str' and 'int'
```

Handlers are checked from top to bottom — put the more specific type first. `except (A, B) as e` catches any of the listed ones.

## raise

```python
def withdraw(balance: int, amount: int) -> int:
    if amount <= 0:
        raise ValueError(f"amount must be positive, got {amount}")
    if amount > balance:
        raise RuntimeError("insufficient funds")
    return balance - amount


print(withdraw(100, 30))
for amount in (-5, 500):
    try:
        withdraw(100, amount)
    except (ValueError, RuntimeError) as e:
        print(type(e).__name__, "|", e, "|", e.args)
```

```text
70
ValueError | amount must be positive, got -5 | ('amount must be positive, got -5',)
RuntimeError | insufficient funds | ('insufficient funds',)
```

Raise the type that describes the problem: `ValueError` — a wrong value, `TypeError` — a wrong type, `KeyError`/`IndexError` — no key or index, `RuntimeError` — a general runtime error. `e.args` holds the constructor arguments.

## Custom exceptions

```python
class ShopError(Exception):
    """Base class for all errors of the shop."""


class OutOfStock(ShopError):
    def __init__(self, item: str, wanted: int, left: int) -> None:
        super().__init__(f"{item}: wanted {wanted}, only {left} left")
        self.item, self.wanted, self.left = item, wanted, left


class PaymentDeclined(ShopError):
    pass


def buy(item: str, qty: int, stock: dict[str, int]) -> None:
    if stock.get(item, 0) < qty:
        raise OutOfStock(item, qty, stock.get(item, 0))


try:
    buy("pen", 5, {"pen": 2})
except ShopError as e:          # one handler for the whole family
    print(type(e).__name__, "-", e)
    print(e.left, isinstance(e, Exception))
```

```text
OutOfStock - pen: wanted 5, only 2 left
2 True
```

- Inherit from `Exception`, not `BaseException`.
- A library base class lets callers catch all its errors with one `except`.
- Keep error data in attributes — the calling code can react to it.

## How to read a traceback

```python
def load(config: dict) -> int:
    return int(config["port"])


def start(config: dict) -> None:
    port = load(config)
    print("listening on", port)


start({"port": "8000"})
start({"host": "localhost"})
```

```text
listening on 8000
Traceback (most recent call last):
  File "snippet.py", line 11, in <module>
    start({"host": "localhost"})
    ~~~~~^^^^^^^^^^^^^^^^^^^^^^^
  File "snippet.py", line 6, in start
    port = load(config)
  File "snippet.py", line 2, in load
    return int(config["port"])
               ~~~~~~^^^^^^^^
KeyError: 'port'
```

A traceback is read from the bottom up: the last line is the type and message, above it — the place where the exception occurred, above that — the chain of calls that led there. `^^^^` points at the expression. The first call worked, the second failed inside `load`.

## EAFP and LBYL

```python
settings = {"theme": "dark"}

# LBYL: look before you leap
if "lang" in settings:
    lang = settings["lang"]
else:
    lang = "en"

# EAFP: easier to ask forgiveness than permission
try:
    lang2 = settings["lang"]
except KeyError:
    lang2 = "en"

print(lang, lang2, settings.get("lang", "en"))
```

```text
en en en
```

Python encourages EAFP — "easier to ask forgiveness": try it and handle the exception. For dictionaries `dict.get(key, default)` is often best.

## with and files

```python
from pathlib import Path

path = Path("notes.txt")
with open(path, "w", encoding="utf-8") as f:
    f.write("first line\n")
print(f.closed)                         # closed even though we did not call close()

try:
    with open(path, encoding="utf-8") as f:
        print(f.readline().strip())
        raise RuntimeError("boom")
except RuntimeError as e:
    print("caught:", e, "| closed:", f.closed)
```

```text
True
first line
caught: boom | closed: True
```

`with` closes the file on leaving the block — both on normal completion and on an exception. Do not open files without `with`.

## Built-in exceptions

| Exception | When |
|---|---|
| `ValueError` | a value of the right type, but invalid (`int("x")`) |
| `TypeError` | an operation on an unsuitable type (`"1" + 1`) |
| `KeyError`, `IndexError` | no key in a dict, an index outside a list |
| `AttributeError` | an object has no such attribute |
| `NameError` | a name is not defined |
| `ZeroDivisionError` | division by zero |
| `FileNotFoundError`, `PermissionError` | file system errors (`OSError`) |
| `ImportError`, `ModuleNotFoundError` | an import error |
| `StopIteration` | an iterator is exhausted |
| `NotImplementedError` | a method must be overridden |
| `TimeoutError`, `ConnectionError` | a timeout, the network |

## Common mistakes

- `except:` or `except Exception: pass` — errors vanish without a trace.
- A `try` that is too large: someone else's code falls under the handler.
- A message without context: `raise ValueError("bad")` instead of the value and the reason.
- Exceptions for ordinary logic branching.
- A file without `with`.

## Related materials

- [Advanced theory](advanced.en.md): chains, groups, context managers
- [C#: exceptions](../../../csharp/modules/08-exceptions/basics.en.md) — compare `try/catch/finally` and `using`

## Sources

- [Python Tutorial: Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html)
- [Built-in Exceptions](https://docs.python.org/3/library/exceptions.html)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [Glossary: EAFP](https://docs.python.org/3/glossary.html#term-EAFP)
