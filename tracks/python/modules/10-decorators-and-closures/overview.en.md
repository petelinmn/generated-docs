---
title: "Decorators and closures"
lang: en
track: python
kind: module
doc: overview
slug: 10-decorators-and-closures
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Decorators and closures

🌐 [Русский](overview.ru.md) · **English**

> Closures — functions that remember their environment — and the decorators built on them: how to add behaviour (logging, caching, retries, permission checks) to functions and classes without changing their code.

## In short

A function created inside another function sees its variables and keeps them after it returns — this is a **closure**. A **decorator** is a function that takes a function and returns a new one, usually a wrapper around the original. Writing `@decorator` above `def` is shorthand for `f = decorator(f)`. This is how `@property`, `@cache`, `@dataclass`, FastAPI routes and pytest fixtures work.

## Key ideas

- Name lookup: Local → Enclosing → Global → Built-in (LEGB).
- Rebinding a variable of the enclosing function requires `nonlocal`.
- A decorator runs once — when the function is defined.
- A wrapper takes `*args, **kwargs` and is marked `@functools.wraps(func)`.
- A decorator with parameters is a three-level factory.
- Classes can be decorated too; a class can be a decorator.

## Minimal example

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

## When to use and when not

| Situation | Approach |
|---|---|
| Cross-cutting concerns: logs, metrics, caching, retries, permissions | a decorator |
| Registering handlers (routes, events, plugins) | a decorator that returns the function without a wrapper |
| State shared between calls | a closure or a class with `__call__` |
| Logic that changes the meaning of the function | an explicit call, not a hidden decorator |
| A resource for the duration of a block | a context manager ([06](../06-exceptions-and-context-managers/overview.en.md)) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | LEGB scopes, closures, nonlocal, a simple decorator, functools.wraps, built-in decorators |
| [2. Advanced theory](advanced.en.md) | decorators with parameters, class decorators, a class as a decorator, stacking, typing, async |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [09 · Type hints](../09-type-hints/overview.en.md), [08 · Comprehensions and functional style](../08-comprehensions-and-functional/overview.en.md)
- Next: [11 · Files and I/O](../11-files-and-io/overview.en.md)
- Library: tenacity — ready-made retry decorators
- Analogues: [JavaScript: closures and functional style](../../../javascript/modules/10-closures-and-functional/overview.en.md), [C#: delegates, events, lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [Go functions, structs and methods](../../../golang/modules/03-functions-structs-methods/overview.en.md)
- [Rust macros](../../../rust/modules/17-macros/overview.en.md)
- `functools.cache` as a dynamic programming tool: [Dynamic programming](../../../algorithms/modules/11-dynamic-programming/overview.en.md)
- [02 · Views, URLs, templates (Django)](../../../django/modules/02-views-urls-templates/overview.en.md)
