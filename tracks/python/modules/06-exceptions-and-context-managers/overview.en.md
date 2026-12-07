---
title: "Exceptions and context managers"
lang: en
track: python
kind: module
doc: overview
slug: 06-exceptions-and-context-managers
part: 1
levels: [1, 2, 3, 4]
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exceptions and context managers

🌐 [Русский](overview.ru.md) · **English**

> How Python reports and handles errors: `try/except`, custom exceptions, exception chains and groups, plus `with` and context managers for reliable resource release.

## In short

A runtime error is an **exception**: an object that is raised (`raise`) and travels up the call stack until an `except` catches it. `else` runs on success, `finally` always. Custom exceptions inherit from `Exception` and form a domain hierarchy. A **context manager** (`with`) guarantees releasing a resource — a file, a lock, a connection — even on an error.

## Key ideas

- Catch specific exceptions, not everything.
- `else` is the success code, `finally` is cleanup that always runs.
- Your own exception hierarchy: a library base class and specific subclasses.
- `raise … from e` keeps the cause, a bare `raise` passes the exception on.
- `ExceptionGroup` and `except*` (3.11+) — for several errors at once.
- `with` calls `__exit__` on any outcome; `contextlib` simplifies custom managers.

## Minimal example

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

## When to use and when not

| Situation | What to do |
|---|---|
| An expected input, network or file error | `try/except` with a specific type |
| A function's contract is violated | `raise ValueError`/`TypeError` or a custom exception |
| A resource must be closed | `with` |
| Ordinary logic branching | `if`, not exceptions |
| Checking internal invariants while debugging | `assert` (but not for input data) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | try/except/else/finally, the exception hierarchy, raise, custom exceptions, reading a traceback, with |
| [2. Advanced theory](advanced.en.md) | exception chaining, add_note, ExceptionGroup and except*, custom context managers, contextlib |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn python 06-exceptions-and-context-managers level 5` |
| 6. Tests | not created yet — `/learn python 06-exceptions-and-context-managers level 6` |

## Related materials

- Before: [05 · OOP](../05-oop/overview.en.md)
- Next: [07 · Iterators and generators](../07-iterators-and-generators/overview.en.md)
- Analogues: [C#: exceptions](../../../csharp/modules/08-exceptions/overview.en.md), [JavaScript: errors and debugging](../../../javascript/modules/14-errors-and-debugging/overview.en.md)
- [Recipe: logging setup](../../recipes/logging-setup/overview.en.md) — exceptions in logs
- [Go errors](../../../golang/modules/05-errors/overview.en.md)
