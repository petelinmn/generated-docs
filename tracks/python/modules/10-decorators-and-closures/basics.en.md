---
title: "Decorators and closures: basics"
lang: en
track: python
kind: module
doc: basics
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Decorators and closures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Control flow and functions](../03-control-flow-and-functions/basics.en.md), [08 · Comprehensions and the functional style](../08-comprehensions-and-functional/basics.en.md#functions-as-values) · **Time:** ~2.5 h

## What this module is about

The shop has a dozen functions that need the same things: write the call to a log, repeat a request on a network failure, check permissions, remember the result of a heavy calculation. Copying these lines into every function multiplies errors and hides the point behind service code. A decorator moves such behaviour into one place and "puts it on" a function with the single line `@name`. To understand how it works closures are needed — functions that remember the environment in which they were created.

By the end of the module the reader can:

- explain how a name is looked up by the LEGB rule and use `nonlocal`;
- write closures and understand what exactly they remember;
- write decorators, including with parameters, and keep metadata through `functools.wraps`;
- apply the built-in `@property`, `@staticmethod`, `@lru_cache` and choose between a decorator and an ordinary call.

## How a decorator works

An analogy: a function is a gift, a decorator is wrapping paper. Inside is the same gift, but outside the needed look appears: a pretty wrapper, a label with an inscription, protection from scratches. The recipient handles the box the same way as the gift, but extra actions are performed before handing it over.

```mermaid
sequenceDiagram
    participant C as calling code
    participant W as wrapper (decorator)
    participant F as original function
    C->>W: fetch_price("mouse")
    W->>W: action before (log, check)
    W->>F: func(*args, **kwargs)
    F-->>W: result
    W->>W: action after (cache, timing)
    W-->>C: result
```

Definitions:

- **Closure** — a function together with the values of the enclosing function's variables that it uses.
- **Decorator** — a function that takes a function and returns a new one (usually a wrapper over it).
- **Wrapper** — an inner function that replaces the original; it calls it and performs extra actions.


## LEGB scopes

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

A name is looked up in order: **L**ocal (the current function) → **E**nclosing (the enclosing functions) → **G**lobal (the module) → **B**uilt-in (`len`, `print`). An assignment inside a function creates a local name and does not change the outer one.

## Closures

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

`increment` outlived the call of `make_counter` and remembers its `count`. Each call of `make_counter` has its own cell. `nonlocal` is needed because `count += 1` is a rebinding. Without it Python considers `count` local:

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

To mutate an object (rather than a name) `nonlocal` is not needed:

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

## A simple decorator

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

A decorator is a function `func → wrapper`. `@timed` above `def` is the same as `slow_sum = timed(slow_sum)`. The wrapper takes `*args, **kwargs` to fit any signature and returns the result of the original function.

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

Without `wraps` the function "loses" its name and documentation — logs, tracebacks and `help()` show `wrapper`. Always use `@functools.wraps(func)`.

A typical decorator in full:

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

## Built-in decorators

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

| Decorator | What it does |
|---|---|
| `@property` | a method as an attribute ([05 · OOP](../05-oop/basics.en.md)) |
| `@classmethod`, `@staticmethod` | a class method, a static method |
| `@dataclass` | generates `__init__`, `__repr__`, `__eq__` |
| `@functools.cache`, `@lru_cache` | memoization ([08](../08-comprehensions-and-functional/advanced.en.md#cache-and-lru_cache)) |
| `@functools.wraps` | wrapper metadata |
| `@contextlib.contextmanager` | a context manager from a generator |
| `@abc.abstractmethod`, `@typing.override` | an abstract method, an override |

## A scenario: repeating a request, a cache and permissions

Three typical tasks of the shop are solved by three decorators.

**Repeating on a network failure.** A call to the price service sometimes fails with `ConnectionError`; the attempt must be repeated, but a limited number of times. The number of attempts is a parameter, so the decorator gets one more level: a function that takes parameters and returns the decorator proper.

```python
import functools

calls = {"n": 0}


def retry(times):
    def decorator(func):
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            last = None
            for attempt in range(1, times + 1):
                try:
                    return func(*args, **kwargs)
                except ConnectionError as e:
                    last = e
                    print(f"attempt {attempt} failed: {e}")
            raise last
        return wrapper
    return decorator


@retry(times=3)
def fetch_price(sku):
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("timeout")
    return {"mouse": 12.5}[sku]


print(fetch_price("mouse"), calls["n"])


@retry(times=2)
def always_fails():
    raise ConnectionError("down")


try:
    always_fails()
except ConnectionError as e:
    print("gave up:", e)
```

```text
attempt 1 failed: timeout
attempt 2 failed: timeout
12.5 3
attempt 1 failed: down
attempt 2 failed: down
gave up: down
```

### Walkthrough

- `@retry(times=3)` first calls `retry(3)`, gets `decorator` and applies it to the function: `fetch_price = retry(3)(fetch_price)`. Three nested functions: parameters → function → call.
- The first two attempts of `fetch_price` failed (`calls["n"]` was less than 3), the third returned `12.5`. The calling code does not see the repeats.
- For `always_fails` both attempts fail; after the last one the exception is raised again and the calling code handles it. The final error must not be silently "swallowed".
- The parameter `times` is available to the wrapper through the closure — this is the remembered environment.

**Caching a result.** A heavy calculation with the same arguments needs to be done only once:

```python
def cached(func):
    store = {}

    @functools.wraps(func)
    def wrapper(*args):
        if args not in store:
            store[args] = func(*args)
        return store[args]

    wrapper.cache = store
    return wrapper


@cached
def slow_tax(price):
    print("computing", price)
    return round(price * 0.2, 2)


print(slow_tax(100), slow_tax(100), slow_tax(50))
print(slow_tax.cache)


@functools.lru_cache(maxsize=None)
def fib(n):
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(fib(50), fib.cache_info().hits > 0)
```

```text
computing 100
computing 50
20.0 20.0 10.0
{(100,): 20.0, (50,): 10.0}
12586269025 True
```

The `computing` lines are printed before the final line because `print` first evaluates all three arguments and only then outputs. For `100` the calculation ran once, the second call took the value from `store`. The dictionary `store` lives in the closure — one per decorated function. The standard library's ready solution is `functools.lru_cache`: without it the recursive `fib(50)` would need billions of calls. Only pure functions (whose result depends only on arguments) can be cached, and arguments must be hashable.

**Checking permissions.** The wrapper calls the original function only if a condition holds:

```python
def admin_only(func):
    @functools.wraps(func)
    def wrapper(user, *args, **kwargs):
        if user != "admin":
            raise PermissionError(f"{user} may not call {func.__name__}")
        return func(user, *args, **kwargs)
    return wrapper


@admin_only
def delete_order(user, oid):
    return f"order {oid} deleted"


print(delete_order("admin", 7))
try:
    delete_order("ann", 7)
except PermissionError as e:
    print("PermissionError:", e)


@retry(3)
@admin_only
def stacked(user):
    return "ok"


print(stacked.__name__, stacked("admin"))
```

```text
order 7 deleted
PermissionError: ann may not call delete_order
stacked ok
```

Decorators can be stacked: `@retry(3)` over `@admin_only` is `retry(3)(admin_only(stacked))`. They are applied bottom to top but execute "from outside in": first the `retry` code, then `admin_only`, then the function itself. Thanks to `functools.wraps` the name is preserved: `stacked`, not `wrapper`.

## Decorating methods, order of application and a frequent mistake

A decorator works with class methods too: `self` arrives in the wrapper as the first element of `*args` and is passed on unchanged.

```python
import functools
import inspect


def log_calls(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        print(f"call {func.__name__}")
        return func(*args, **kwargs)
    return wrapper


class Cart:
    def __init__(self):
        self.items = []

    @log_calls
    def add(self, name, qty=1):
        self.items.append((name, qty))
        return len(self.items)


c = Cart()
print(c.add("pen", qty=2))
print(inspect.signature(Cart.add))
print(Cart.add.__wrapped__.__name__)
print(Cart.add.__wrapped__(c, "cable"))
```

```text
call add
1
(self, name, qty=1)
add
2
```

`functools.wraps` not only copies the name but also stores the original function in `__wrapped__`: so `inspect.signature` shows the real signature `(self, name, qty=1)` rather than `(*args, **kwargs)`, and access to `__wrapped__` lets one call the function bypassing the wrapper — for example in a test (the last line does not print `call add`).

### Order of application

```python
def a(f):
    print("apply a")

    def w(*x):
        print("run a")
        return f(*x)
    return w


def b(f):
    print("apply b")

    def w(*x):
        print("run b")
        return f(*x)
    return w


@a
@b
def target():
    print("run target")


target()
```

```text
apply b
apply a
run a
run b
run target
```

Decorators are applied bottom to top (`b`, then `a`) but run top to bottom: the outermost wrapper (`a`) fires first. So order matters: if the cache stands above the permission check and the cache key does not include the user, an administrator's cached result is handed to other users without a check; the permission check is placed above the cache.

### Forgotten parentheses

The most frequent mistake with parameterised decorators is to write `@retry` instead of `@retry(times=3)`:

```python
@retry
def fetch(sku):
    return sku


print(type(fetch).__name__, fetch.__name__)
print(fetch("mouse"))
```

```text
function decorator
<function retry.<locals>.decorator.<locals>.wrapper at 0x...>
```

`fetch` itself was passed to `retry` as the parameter `times`, and the function `decorator` was returned. Now the name `fetch` points to `decorator`, and the call `fetch("mouse")` does not run the original code but silently returns one more wrapper. There is no error, and the problem shows far from the place of the mistake — it looks like "the function returned a strange object". The sign: the decorated function's name turned out to be `decorator` and the result is a function. Protection is type checking ([module 09](../09-type-hints/basics.en.md)) and tests that call the decorated function.

## When to use what

| Task | Choice | Why |
|---|---|---|
| the same behaviour around many functions | a decorator | logic in one place |
| behaviour depends on a parameter (number of retries) | a decorator with parameters | three levels of nesting |
| remember a value between calls | a closure | state is encapsulated |
| state is complex, with several methods | a class | a closure becomes unwieldy |
| the result depends only on arguments | `@functools.lru_cache` | a ready solution |
| a one-off wrapper for a single call | an ordinary function | a decorator is excessive |
| the logic is really different in each place | ordinary code | a decorator hides differences |

Comparison with other languages: Python decorators are an analogue of aspect attributes and filters in C# (for example `[Authorize]`) and TypeScript decorators. The difference: in Python they are ordinary functions that can be written, called and combined without a framework's special syntax.

## Try it yourself

1. What happens if `@functools.wraps(func)` is removed from `retry`? How does it show in `fetch_price.__name__`?
2. Why is `@cached` unsuitable for a function that takes a list?
3. Change `retry` so that a pause of `delay` seconds is kept between attempts. Which nesting level does the parameter get?
4. In what order do `retry` and `admin_only` run on a call `stacked("ann")` and how many attempts are made?

<details>
<summary>Answers</summary>

1. `fetch_price.__name__` becomes `wrapper`, `__doc__` becomes `None`: in logs and tracebacks the function "loses" its name.
2. The key of the dictionary `store` is a tuple of arguments, and a list cannot be hashed: `TypeError: unhashable type: 'list'`.
3. The parameters are accepted by the outer function: `def retry(times, delay)`, and `time.sleep(delay)` is added in `wrapper` between attempts. There are still three levels.
4. First `retry`, then `admin_only`; `admin_only` raises `PermissionError`, and `retry` catches only `ConnectionError`, so the error leaves at once, after a single attempt.

</details>

## Common mistakes

- Forgetting `return result` in the wrapper — the function starts returning `None`.
- Forgetting `functools.wraps`.
- Mixing up `@decorator()` and `@decorator`: parameters require brackets.
- Expecting the decorator code to run on every call: it runs at definition time, and on a call only the wrapper runs.

## Summary

- A name is looked up by LEGB; `nonlocal` lets an inner function rebind a variable of the enclosing one.
- A closure remembers the environment's variables, not their values at creation time.
- A decorator is a function `func → wrapper`; `@name` is equivalent to `func = name(func)`; parameters add one more level of nesting.
- `@functools.wraps(func)` keeps the name and documentation; for caching there is the ready `@functools.lru_cache`.
- A decorator is chosen when the same behaviour is needed around many functions; otherwise ordinary code is simpler.

**Next:** functions and data can now be built into complex programs, but data lives only in memory so far. The [next module](../11-files-and-io/basics.en.md) explains how to read and write files, work with paths, encodings and the JSON, CSV and TOML formats.

## Related materials

- [Advanced theory](advanced.en.md): parameters, classes, async, typing
- [JavaScript: closures](../../../javascript/modules/10-closures-and-functional/basics.en.md)

## Sources

- [Python Tutorial: Scopes and Namespaces](https://docs.python.org/3/tutorial/classes.html#python-scopes-and-namespaces)
- [The nonlocal statement](https://docs.python.org/3/reference/simple_stmts.html#the-nonlocal-statement)
- [Glossary: decorator](https://docs.python.org/3/glossary.html#term-decorator)
- [Function definitions (decorators)](https://docs.python.org/3/reference/compound_stmts.html#function-definitions)
- [functools.wraps](https://docs.python.org/3/library/functools.html#functools.wraps)
