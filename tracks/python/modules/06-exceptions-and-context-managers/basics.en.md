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
updated: 2026-12-24
---

# Exceptions and context managers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · OOP](../05-oop/overview.en.md) · **Time:** ~2.5 h

## What this module is about

In [module 05](../05-oop/basics.en.md) the order's methods checked rules and raised `ValueError`. But an error is not the end of a program: it must be decided who handles it, how to report the cause and how to reliably release resources (a file, a connection, a stock reservation) if something went wrong halfway. Exceptions and context managers serve this.

By the end of the module the reader can:

- catch errors with `try`/`except`/`else`/`finally` and choose the right type;
- raise exceptions and create a hierarchy of one's own;
- read a traceback and explain how an exception "bubbles up" the call stack;
- apply `with` and write one's own context managers.

## How exceptions work

An analogy: an exception is an alarm at a factory. A worker (a function) presses the button if they cannot continue. If they have no instruction (`except`), the signal goes to the superior, and so up the chain of calls until someone handles it or stops the whole enterprise (the program ends with a message).

```mermaid
flowchart TD
    A["level1: try ... except KeyError"] --> B["level2"]
    B --> C["level3: raise KeyError"]
    C -. "bubbles up" .-> B
    B -. "no handler" .-> A
    A --> D["except caught it: work continues"]
```

Definitions:

- **Exception** — an error object; all are subclasses of `BaseException`, and user-defined ones are subclasses of `Exception`.
- **Call stack** — the chain of functions called one from another; an exception goes from the deepest upwards.
- **Context manager** — an object for `with`: it does preparation on entry and cleanup on exit, even if an error happened inside.

## How an exception passes through the stack

```python
def level3():
    raise KeyError("sku-9")


def level2():
    print("level2 start")
    level3()
    print("level2 end")        # never runs


def level1():
    try:
        level2()
    except KeyError as e:
        print("caught", repr(e))
    print("level1 continues")


level1()
```

```text
level2 start
caught KeyError('sku-9')
level1 continues
```

### Walkthrough

- `level3` raises the exception; the code after `raise` runs neither in `level3` nor in `level2` (the line `level2 end` is absent from the output).
- `level2` has no `try`, so the exception goes higher. The handler in `level1` caught it, after which execution continued: `level1 continues`.
- Catch where it is known **what to do** with the error: retry, substitute a default value, show a message to the user. If there is nothing to do at this level, it is better to let the exception pass higher than to swallow it.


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

## A scenario: reserving stock with rollback

When placing an order the shop reserves lines in stock. If the second line lacks stock, the reservation of the first must be undone, otherwise the goods "hang" reserved. This is a task of "preparation — action — cleanup in any outcome", that is, for a context manager.

```python
from contextlib import contextmanager


class OutOfStock(Exception):
    pass


class Warehouse:
    def __init__(self, stock):
        self.stock = dict(stock)
        self.reserved = {}

    def reserve(self, item, qty):
        if self.stock.get(item, 0) < qty:
            raise OutOfStock(f"{item}: need {qty}, have {self.stock.get(item, 0)}")
        self.stock[item] -= qty
        self.reserved[item] = self.reserved.get(item, 0) + qty

    def rollback(self):
        for item, qty in self.reserved.items():
            self.stock[item] += qty
        self.reserved.clear()


@contextmanager
def reservation(wh):
    try:
        yield wh
    except Exception:
        wh.rollback()
        raise
    else:
        wh.reserved.clear()       # commit


wh = Warehouse({"mouse": 5, "cable": 1})
with reservation(wh):
    wh.reserve("mouse", 2)
print(wh.stock)

try:
    with reservation(wh):
        wh.reserve("mouse", 1)
        wh.reserve("cable", 3)
except OutOfStock as e:
    print("failed:", e)
print(wh.stock)
```

```text
{'mouse': 3, 'cable': 1}
failed: cable: need 3, have 1
{'mouse': 3, 'cable': 1}
```

### Walkthrough

- The first `with` block passed without errors: the stock of mice dropped from 5 to 3, the reservation is "committed" (cleared without returning).
- In the second block `reserve("mouse", 1)` successfully took one more mouse and `reserve("cable", 3)` raised `OutOfStock`. The manager caught the exception, called `rollback()` (the mouse returned) and raised the exception further through `raise`: the final stock is as before — `{'mouse': 3, 'cable': 1}`.
- The `reserve` function knows nothing about rollback or `with`: cleanup is moved to one place, and calling code cannot forget it.
- A bare `raise` re-raises the current exception. If a handler caught the error and did not raise it again, the error is considered handled and the calling code will not learn about it.

### A manager as a class

The same behaviour can be written as a class with `__enter__` and `__exit__` methods:

```python
class Timer:
    def __enter__(self):
        print("enter")
        return self

    def __exit__(self, exc_type, exc, tb):
        print("exit", exc_type.__name__ if exc_type else None)
        return False


with Timer():
    print("body")
try:
    with Timer():
        1 / 0
except ZeroDivisionError:
    print("propagated")
```

```text
enter
body
exit None
enter
exit ZeroDivisionError
propagated
```

`__exit__` receives the type, value and traceback of the exception (or `None` if there was no error). Returning `False` means "the exception is not handled, pass it on"; `True` would suppress it — this is done rarely and deliberately.

## Exception chains

If while handling one error another must be reported, the cause is kept through `raise ... from ...`:

```python
try:
    try:
        int("x")
    except ValueError as e:
        raise RuntimeError("cannot parse order") from e
except RuntimeError as e:
    print(e, "| cause:", repr(e.__cause__))
```

```text
cannot parse order | cause: ValueError("invalid literal for int() with base 10: 'x'")
```

The top-level error speaks of a business problem ("the order was not parsed"), and the original stays in `__cause__` and is shown in the traceback. This way information for debugging is not lost.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| an expected input error (a bad number) | `try/except ValueError` near the place of error | recovery is possible |
| an error of the calling code (a wrong argument) | `raise ValueError(...)` | the problem is not here |
| a resource must be closed in any outcome | `with` | guarantees cleanup |
| "all or nothing" (reservations, transactions) | your own manager with rollback | rollback in one place |
| an error of your own domain | your own exception from a common base | one `except ShopError` for the whole family |
| checking validity before an action | `if` (LBYL) | when the check is cheap and not racy |
| trying and handling failure | `try` (EAFP) | when the check is complex or racy |

Comparison with other languages: Python exceptions are the analogue of `try/catch/finally` in C# and JavaScript; the `else` block of `try` and `with` context managers correspond to `using` in C#. In Python exceptions are also used for ordinary flow control (for example `StopIteration` in iterators — [module 07](../07-iterators-and-generators/overview.en.md)), so the EAFP style is more customary here than in C#.

## Try it yourself

1. What happens if `raise` after `rollback()` is removed from `reservation`? What does the calling code see?
2. Replace `raise RuntimeError("cannot parse order") from e` with `raise RuntimeError("cannot parse order")`. How does `e.__cause__` change and what does the traceback show?
3. Make `Timer.__exit__` suppress `ZeroDivisionError`. What does the program print?

<details>
<summary>Answers</summary>

1. The exception will be suppressed: `rollback` runs, but the calling code continues as if there were no error and will not learn about the stock shortage.
2. Without `from`, `__cause__` is `None`, but Python still keeps the original error in `__context__` and the traceback shows both: "During handling of the above exception, another exception occurred". With `from e` the wording is different: "The above exception was the direct cause of the following exception".
3. If `__exit__` returns `True` when `exc_type is ZeroDivisionError`, the exception does not escape: `enter`, `exit ZeroDivisionError` are printed, but `propagated` is not.

</details>

## Common mistakes

- `except:` or `except Exception: pass` — errors vanish without a trace.
- A `try` that is too large: someone else's code falls under the handler.
- A message without context: `raise ValueError("bad")` instead of the value and the reason.
- Exceptions for ordinary logic branching.
- A file without `with`.

## Summary

- An exception goes up the call stack to the first matching `except`; catch where it is known what to do.
- `try`/`except`/`else`/`finally`: `else` — if there was no error, `finally` — always.
- Custom exceptions are built as a hierarchy from a common base class; `raise ... from ...` keeps the cause.
- `with` guarantees cleanup in any outcome; your own manager is written with `@contextmanager` or `__enter__`/`__exit__`.
- An exception must not be swallowed silently: either handle it meaningfully or let it pass higher.

**Next:** `for` iterates collections, and `with` and exceptions manage resources — but how does iteration itself work and how to process data that does not fit in memory? The [next module](../07-iterators-and-generators/basics.en.md) explains iterators and generators.

## Related materials

- [Advanced theory](advanced.en.md): chains, groups, context managers
- [C#: exceptions](../../../csharp/modules/08-exceptions/basics.en.md) — compare `try/catch/finally` and `using`

## Sources

- [Python Tutorial: Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html)
- [Built-in Exceptions](https://docs.python.org/3/library/exceptions.html)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [Glossary: EAFP](https://docs.python.org/3/glossary.html#term-EAFP)
