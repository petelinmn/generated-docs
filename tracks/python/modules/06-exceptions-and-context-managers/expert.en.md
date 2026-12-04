---
title: "Exceptions and context managers: expert"
lang: en
track: python
kind: module
doc: expert
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exceptions and context managers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

The top-level hierarchy:

```python
def tree(cls, depth=0, max_depth=1):
    print("  " * depth + cls.__name__)
    if depth < max_depth:
        for sub in sorted(cls.__subclasses__(), key=lambda c: c.__name__):
            if sub.__module__ == "builtins":
                tree(sub, depth + 1, max_depth)


tree(BaseException)
```

```text
BaseException
  BaseExceptionGroup
  Exception
  GeneratorExit
  KeyboardInterrupt
  SystemExit
```

| Class | Peculiarity |
|---|---|
| `BaseException` | the root; only system exceptions inherit from it directly |
| `SystemExit` | `sys.exit()`; not caught by `except Exception` |
| `KeyboardInterrupt` | Ctrl+C; not caught by `except Exception` |
| `GeneratorExit` | closing a generator |
| `BaseExceptionGroup` / `ExceptionGroup` | exception groups; `ExceptionGroup` — only of `Exception`s |
| `Exception` | the base for all regular and custom exceptions |

| Attribute or function | Purpose |
|---|---|
| `e.args` | the constructor arguments |
| `e.__cause__`, `e.__context__`, `e.__suppress_context__` | the explicit cause, the implicit context, the `from None` flag |
| `e.__traceback__` | the traceback object |
| `e.add_note(s)`, `e.__notes__` | notes (3.11+) |
| `e.with_traceback(tb)` | replace the traceback |
| `sys.exception()` | the exception currently being handled (3.11+) |
| `traceback.format_exception(e)`, `traceback.print_exc()` | a traceback as text |
| `eg.exceptions`, `eg.split(T)`, `eg.subgroup(pred)`, `eg.derive(excs)` | working with a group |

| Protocol | Methods |
|---|---|
| A context manager | `__enter__()`, `__exit__(exc_type, exc, tb)` → true suppresses |
| Asynchronous | `__aenter__()`, `__aexit__(...)`; `async with` |

## Internals

- **The exception table.** Since Python 3.11 a `try` costs almost nothing when there is no exception: the compiler builds a table of bytecode ranges and handlers, and it is searched only on `raise` ("zero-cost" exceptions).
- **Stack unwinding.** An exception travels from frame to frame; each frame is added to the traceback, and `finally` and `__exit__` run along the way.
- **`with`** compiles into a call to `__enter__`, the block and `__exit__` in a handler that is called on any exit: normal, `return`, `break` or an exception.
- **The current exception** is available through `sys.exception()` inside a handler; outside it — `None`:

```python
import sys
import traceback

try:
    {}["key"]
except KeyError:
    exc = sys.exception()            # the exception being handled (3.11+)
    print(type(exc).__name__, exc.__traceback__.tb_lineno)
    print(traceback.format_exception_only(exc)[-1].strip())
print(sys.exception())
```

```text
KeyError 5
KeyError: 'key'
None
```

- `__exit__` receives the exception's type, object and traceback:

```python
class Show:
    def __enter__(self):
        return "resource"

    def __exit__(self, exc_type, exc, tb):
        print(exc_type, repr(exc), type(tb).__name__)
        return True


with Show() as r:
    print(r)
with Show():
    raise ValueError("oops")
```

```text
resource
None None NoneType
<class 'ValueError'> ValueError('oops') traceback
```

## Gotchas

### The exception name is deleted

```python
try:
    1 / 0
except ZeroDivisionError as e:
    pass

try:
    print(e)
except NameError as err:
    print("NameError:", err)
```

```text
NameError: name 'e' is not defined
```

At the end of `except … as e` Python runs `del e` to break the reference cycle exception → traceback → frame → exception. Save what you need into another variable.

### return in finally

```python
def risky() -> str:
    try:
        raise RuntimeError("lost")
    finally:
        return "finally wins"   # swallows the exception


print(risky())
```

```text
finally wins
snippet.py:5: SyntaxWarning: 'return' in a 'finally' block
  return "finally wins"   # swallows the exception
```

`return` (as well as `break` and `continue`) in `finally` suppresses the exception. Since Python 3.14 this is a `SyntaxWarning` (PEP 765); do not write code like this.

### A bare except

```python
import sys

for attempt in range(1, 4):
    try:
        if attempt == 2:
            sys.exit(0)         # raises SystemExit
        print(f"attempt {attempt}: ok")
    except:                     # catches SystemExit and KeyboardInterrupt too
        print(f"attempt {attempt}: swallowed")
print("the program did not exit")
```

```text
attempt 1: ok
attempt 2: swallowed
attempt 3: ok
the program did not exit
```

`except:` caught `SystemExit` — the program did not exit. The same happens with Ctrl+C (`KeyboardInterrupt`). Write `except Exception:`, or better — specific types.

### assert disappears with -O

```python
def price(p: float) -> float:
    assert p >= 0, "price must be non-negative"
    return p


print(price(-1))
```

```console
$ python check.py
Traceback (most recent call last):
  File "check.py", line 6, in <module>
    print(price(-1))
          ~~~~~^^^^
  File "check.py", line 2, in price
    assert p >= 0, "price must be non-negative"
           ^^^^^^
AssertionError: price must be non-negative
$ python -O check.py
-1
```

With `-O` the `assert` checks are removed, and an invalid value passes. For input data — an explicit `if … raise ValueError`.

### Splitting nested groups

`split` and `subgroup` keep the structure of nested groups:

```python
eg = ExceptionGroup("batch", [
    ValueError("a"),
    TypeError("b"),
    ExceptionGroup("nested", [ValueError("c"), KeyError("d")]),
])
match, rest = eg.split(ValueError)
print(repr(match))
print(repr(rest))
print(eg.subgroup(lambda e: isinstance(e, KeyError)))
```

```text
ExceptionGroup('batch', [ValueError('a'), ExceptionGroup('nested', [ValueError('c')])])
ExceptionGroup('batch', [TypeError('b'), ExceptionGroup('nested', [KeyError('d')])])
batch (1 sub-exception)
```

### The cost of exceptions

```python
import timeit

d = {"a": 1}

def lbyl():
    return d["b"] if "b" in d else 0

def eafp():
    try:
        return d["b"]
    except KeyError:
        return 0

def eafp_hit():
    try:
        return d["a"]
    except KeyError:
        return 0

t = {f.__name__: min(timeit.repeat(f, number=200_000, repeat=5)) for f in (lbyl, eafp, eafp_hit)}
print("eafp (key missing) slower than lbyl:", t["eafp"] > t["lbyl"])
print("eafp (key missing) slower than eafp (key found):", t["eafp"] > t["eafp_hit"])
```

```text
eafp (key missing) slower than lbyl: True
eafp (key missing) slower than eafp (key found): True
```

As long as no exception occurs, `try` is almost free (`eafp_hit`). What is expensive is raising and unwinding (`eafp` when the key is missing). If the "error" is a frequent normal case, an `if` check or `dict.get` is faster and clearer.

### A try that is too wide

```python
try:
    user = load_user(uid)
    send_email(user)          # a KeyError here will be reported as "user not found"
except KeyError:
    print("user not found")
```

Keep only the line whose error you handle in `try`; the rest goes to `else`.

## Trade-offs and alternatives

- **Exceptions or return codes**: exceptions cannot be ignored by accident and separate handling from logic; return codes (`None`, `Result` objects) are more explicit for expected outcomes.
- **Custom or built-in types**: custom ones for domain errors; built-in ones (`ValueError`, `TypeError`) for a violated function contract.
- **A manager class or `@contextmanager`**: a class when state and reuse are needed; a generator is shorter for simple cases.
- **`ExceptionGroup`** — when the errors are truly independent and all of them matter; otherwise — the first exception.

## Interview questions

<details><summary>1. When does the `else` block of `try` run?</summary>

Only if there was no exception in `try`. It holds code that must not fall under `except` — so the handler does not catch errors that are not its business.

→ [basics](basics.en.md#tryexceptelsefinally)

</details>

<details><summary>2. How does `except Exception` differ from a bare `except:`?</summary>

A bare `except:` also catches `BaseException`: `KeyboardInterrupt`, `SystemExit`, `GeneratorExit` — the program stops responding to Ctrl+C and `sys.exit`. `except Exception` lets them through.

→ [expert](expert.en.md#a-bare-except)

</details>

<details><summary>3. Why custom exceptions and how to build them?</summary>

So that calling code catches errors of your domain by type. A library base class (`ShopError(Exception)`) and specific subclasses with data in attributes.

→ [basics](basics.en.md#custom-exceptions)

</details>

<details><summary>4. How does `raise X from e` differ from `raise X` inside `except`?</summary>

`from e` sets an explicit cause (`__cause__`, "The above exception was the direct cause…"). Without `from` Python keeps an implicit context (`__context__`, "During handling … another exception occurred"). `from None` hides the context.

→ [advanced](advanced.en.md#exception-chaining)

</details>

<details><summary>5. What does a bare `raise` do?</summary>

It re-raises the exception currently being handled with its original traceback — for logging and passing it on.

→ [advanced](advanced.en.md#re-raising-and-logging)

</details>

<details><summary>6. What are `ExceptionGroup` and `except*`?</summary>

A group of several exceptions (Python 3.11+) — for example, errors of concurrent tasks. `except*` handles the matching exceptions from the group; the rest keep propagating.

→ [advanced](advanced.en.md#exceptiongroup-and-except)

</details>

<details><summary>7. How does `with` work?</summary>

It calls `__enter__` (the result goes to the variable after `as`), runs the block and in any case calls `__exit__(exc_type, exc, tb)`. If `__exit__` returns a true value, the exception is suppressed.

→ [advanced](advanced.en.md#a-custom-context-manager)

</details>

<details><summary>8. How do you write a context manager as a function?</summary>

`@contextlib.contextmanager` and a generator with one `yield`: the code before `yield` is the entry, after it — the exit; `try/finally` around `yield` so that the exit runs on an error too.

→ [advanced](advanced.en.md#contextmanager)

</details>

<details><summary>9. What happens with `return` in `finally`?</summary>

It replaces the result of `try` and silently suppresses the exception. Since Python 3.14 the compiler emits a `SyntaxWarning` (PEP 765).

→ [expert](expert.en.md#return-in-finally)

</details>

<details><summary>10. Why is the name `e` unavailable after `except E as e`?</summary>

Python deletes it at the end of the handler to break the reference cycle "exception → traceback → frame → exception". Save the value you need into another variable.

→ [expert](expert.en.md#the-exception-name-is-deleted)

</details>

<details><summary>11. Why must input data not be checked with `assert`?</summary>

`assert` is removed when running with `-O`; it is a debugging tool for internal invariants, not validation.

→ [expert](expert.en.md#assert-disappears-with--o)

</details>

<details><summary>12. EAFP or LBYL?</summary>

EAFP (`try/except`) is idiomatic in Python and avoids "checked, but it already changed" races; LBYL (`if`) is clearer when the error is a frequent, expected case. An exception is more expensive than a plain check only when it actually occurs.

→ [expert](expert.en.md#the-cost-of-exceptions)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: exceptions](../../../csharp/modules/08-exceptions/expert.en.md)
- [14 · Asyncio](../14-asyncio/overview.en.md)

## Sources

- [Built-in Exceptions: exception hierarchy](https://docs.python.org/3/library/exceptions.html#exception-hierarchy)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [PEP 765: Disallow return/break/continue that exit a finally block](https://peps.python.org/pep-0765/)
- [sys.exception](https://docs.python.org/3/library/sys.html#sys.exception)
- [traceback](https://docs.python.org/3/library/traceback.html)
- [The assert statement](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)
