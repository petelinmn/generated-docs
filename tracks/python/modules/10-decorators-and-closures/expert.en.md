---
title: "Decorators and closures: expert"
lang: en
track: python
kind: module
doc: expert
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Decorators and closures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Form | Equivalent |
|---|---|
| `@d` `def f` | `f = d(f)` |
| `@d(arg)` `def f` | `f = d(arg)(f)` |
| `@a` `@b` `def f` | `f = a(b(f))` |
| `@d` `class C` | `C = d(C)` |
| `@expr` (3.9+, PEP 614) | any expression: `@handlers["x"]`, `@obj.method` |

| `functools.wraps` / `update_wrapper` copies | |
|---|---|
| `WRAPPER_ASSIGNMENTS` | `__module__`, `__name__`, `__qualname__`, `__doc__`, `__annotations__`, `__type_params__` |
| `WRAPPER_UPDATES` | `__dict__` (updated) |
| additionally | `__wrapped__` — a reference to the wrapped function |

| Function attribute | Contents |
|---|---|
| `__closure__` | a tuple of cells or `None` |
| `__code__.co_freevars` | the names of the captured variables |
| `__code__.co_cellvars` | local variables captured by nested functions |
| `__globals__` | the module's dict of global names |

## Internals

- **Cells.** A variable used by a nested function is stored not in the frame but in a cell object. The outer function and the closure refer to the same cell, so changes are visible to both:

```python
def outer():
    a, b = 1, 2

    def inner():
        return a                # only a is captured

    return inner


f = outer()
print(f.__code__.co_freevars, outer.__code__.co_cellvars)
print([c.cell_contents for c in f.__closure__])
```

```text
('a',) ('a',)
[1]
```

- **Scope analysis happens at compile time.** The compiler decides whether a name is local by the presence of an assignment in the function body. That is why `count += 1` without `nonlocal` gives `UnboundLocalError`, even if the assignment comes after the read.
- **`global`** rebinds a module name:

```python
counter = 0


def bump():
    global counter              # rebind the module-level name
    counter += 1


bump(); bump()
print(counter)
```

```text
2
```

- **A decorator runs at definition time**, that is, on module import:

```python
def announce(func):
    print(f"decorating {func.__name__}")      # runs at definition time
    return func


@announce
def a():
    pass


@announce
def b():
    pass


print("module body finished")
a()
```

```text
decorating a
decorating b
module body finished
```

## Gotchas

### Late binding

```python
handlers = []
for name in ("a", "b", "c"):
    def handler():
        return name             # looks name up when called
    handlers.append(handler)
print([h() for h in handlers])

handlers = []
for name in ("a", "b", "c"):
    def handler(name=name):     # default value captured now
        return name
    handlers.append(handler)
print([h() for h in handlers])
```

```text
['c', 'c', 'c']
['a', 'b', 'c']
```

A closure captures the variable, not the value. A default argument is evaluated once at `def` — this fixes the current value.

### A class decorator on a method

```python
import functools


class CountCalls:
    def __init__(self, func):
        functools.update_wrapper(self, func)
        self.func = func

    def __call__(self, *args, **kwargs):
        return self.func(*args, **kwargs)


class Greeter:
    @CountCalls
    def hello(self):
        return "hello"


try:
    Greeter().hello()
except TypeError as e:
    print("TypeError:", e)
```

```text
TypeError: Greeter.hello() missing 1 required positional argument: 'self'
```

Functions are descriptors: on access `obj.method` their `__get__` returns a bound method with `self`. An instance of a decorator class has no `__get__`, so `self` is not passed. The fix is to implement `__get__`:

```python
import functools
import types


class CountCalls:
    def __init__(self, func):
        functools.update_wrapper(self, func)
        self.func = func
        self.calls = 0

    def __call__(self, *args, **kwargs):
        self.calls += 1
        return self.func(*args, **kwargs)

    def __get__(self, obj, objtype=None):    # become a bound method on attribute access
        return self if obj is None else types.MethodType(self, obj)


class Greeter:
    @CountCalls
    def hello(self):
        return "hello"


g = Greeter()
print(g.hello(), g.hello(), Greeter.hello.calls)
```

```text
hello hello 2
```

### __wrapped__ and inspect

```python
import functools
import inspect


def deco(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


@deco
@deco
def area(w: float, h: float = 1.0) -> float:
    return w * h


print(inspect.signature(area))              # follows __wrapped__
print(inspect.unwrap(area) is area.__wrapped__.__wrapped__)
print(area.__wrapped__.__wrapped__(2, 3))   # call the original, bypassing decorators
```

```text
(w: float, h: float = 1.0) -> float
True
6
```

`inspect.signature` follows `__wrapped__` and shows the original signature. Through `__wrapped__` tests can call the function without its decorators.

### Decorators and pickle

A wrapper without `functools.wraps` gets a `__qualname__` like `deco.<locals>.wrapper`, and `pickle` (and therefore `multiprocessing`) cannot find it by name. With `wraps` the name matches the original, and a module-level function is serialized.

## Trade-offs and alternatives

- **A decorator or an explicit call**: a decorator removes repetition but hides behaviour; if the call changes the meaning of the function, call it explicitly.
- **A closure or a class**: a closure is shorter; a class with `__call__` — when methods (`reset`, `stats`) and visible state are needed.
- **A class decorator or a metaclass / `__init_subclass__`**: a decorator applies to one class; `__init_subclass__` — to all subclasses; a metaclass is the most powerful and the most complex option.
- **Your own decorator or a library**: for retries, timeouts, a TTL cache — tenacity, `cachetools`.

## Interview questions

<details><summary>1. What is a closure?</summary>

A function that remembers the variables of the scope where it was created and uses them after leaving it. They are stored in cells (`__closure__`).

→ [basics](basics.en.md#closures)

</details>

<details><summary>2. How does the LEGB rule work?</summary>

A name is looked up in the Local → Enclosing → Global → Built-in scopes. An assignment in a function makes the name local unless there is `global`/`nonlocal`.

→ [basics](basics.en.md#legb-scopes)

</details>

<details><summary>3. When is `nonlocal` needed?</summary>

To **rebind** a variable of the enclosing function. It is not needed to mutate a mutable object (`items.append`).

→ [basics](basics.en.md#closures)

</details>

<details><summary>4. What does a decorator `@d` above a function do?</summary>

It is syntactic sugar for `f = d(f)`: the decorator receives the function and returns a replacement. It runs once — when the function is defined.

→ [basics](basics.en.md#a-simple-decorator)

</details>

<details><summary>5. Why `functools.wraps`?</summary>

It copies `__name__`, `__doc__`, `__qualname__`, `__module__`, annotations and adds `__wrapped__`. Without it debugging, documentation, `inspect.signature` and pytest fixtures break.

→ [basics](basics.en.md#functoolswraps)

</details>

<details><summary>6. How do you write a decorator with parameters?</summary>

A three-level factory: `repeat(times)` returns a decorator, which returns a wrapper.

→ [advanced](advanced.en.md#decorators-with-parameters)

</details>

<details><summary>7. In which order are stacked decorators applied?</summary>

Bottom up: the one closest to the function goes first. A call passes through the wrappers top down.

→ [advanced](advanced.en.md#stacking-decorators)

</details>

<details><summary>8. Why does a class decorator break on methods?</summary>

A class instance is not a descriptor, so `self` is not bound and not passed. A `__get__` returning a `MethodType` is needed.

→ [expert](expert.en.md#a-class-decorator-on-a-method)

</details>

<details><summary>9. Why do all functions created in a loop return the last value?</summary>

Late binding: the closure reads the variable at call time. The value is fixed with a default argument or a factory.

→ [expert](expert.en.md#late-binding)

</details>

<details><summary>10. How do you write a decorator that also works for async functions?</summary>

Check `inspect.iscoroutinefunction(func)` and return an `async def` wrapper with `await func(...)`.

→ [advanced](advanced.en.md#decorators-for-async-functions)

</details>

<details><summary>11. How do you keep types when decorating?</summary>

`ParamSpec` and `TypeVar`: `def deco[**P, R](f: Callable[P, R]) -> Callable[P, R]`.

→ [advanced](advanced.en.md#typing-decorators)

</details>

<details><summary>12. How do you call the original function bypassing the decorator?</summary>

Through `__wrapped__` (added by `functools.wraps`) or `inspect.unwrap`.

→ [expert](expert.en.md#__wrapped__-and-inspect)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Data model and internals](../17-data-model-internals/overview.en.md) — descriptors
- [JavaScript: closures and functional style](../../../javascript/modules/10-closures-and-functional/overview.en.md)

## Sources

- [Execution model: Naming and binding](https://docs.python.org/3/reference/executionmodel.html#naming-and-binding)
- [PEP 614: Relaxing Grammar Restrictions On Decorators](https://peps.python.org/pep-0614/)
- [Descriptor HowTo Guide: Functions and methods](https://docs.python.org/3/howto/descriptor.html#functions-and-methods)
- [inspect.unwrap](https://docs.python.org/3/library/inspect.html#inspect.unwrap)
- [Programming FAQ: UnboundLocalError](https://docs.python.org/3/faq/programming.html#why-am-i-getting-an-unboundlocalerror-when-the-variable-has-a-value)
