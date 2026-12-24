---
title: "Control flow and functions: basics"
lang: en
track: python
kind: module
doc: basics
slug: 03-control-flow-and-functions
part: 1
tags: [if, match, for, while, functions, args, kwargs, scope, default-arguments]
versions: "Python 3.12+ (examples run on 3.13)"
status: draft
updated: 2026-12-24
---

# Control flow and functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and data structures](../02-types-and-data-structures/overview.en.md) · **Time:** ~2.5 h

## What this module is about

In [module 02](../02-types-and-data-structures/basics.en.md) the shop's data — prices, stock, order lines — was laid out in lists, dictionaries and sets. A program that only stores data is useless: it must make decisions ("is delivery free?"), repeat actions ("process every line") and give names to repeating pieces of logic. Conditions, loops and functions serve this.

By the end of the module the reader can:

- branch a program with `if` and `match`;
- iterate over collections and numbers in `for` and `while`, and control a loop with `break`, `continue`, `else`;
- declare functions with ordinary, named and arbitrary-number arguments;
- explain where a variable is visible and why a mutable default value is dangerous.

## How the flow of execution works

An analogy: a program is a recipe. Usually steps go one after another; a condition is "if the dough has not risen, wait"; a loop is "repeat until the eggs run out"; a function is a named separate recipe ("knead the dough") called from the main one.

```mermaid
flowchart TD
    A["start"] --> B{"total >= 100?"}
    B -- yes --> C["shipping 0"]
    B -- no --> D{"total >= 50?"}
    D -- yes --> E["shipping 5"]
    D -- no --> F["shipping 10"]
```

Blocks in Python are marked by **indentation** (usually 4 spaces) after a colon. Lines with the same indentation form a block: there are no curly braces.

## Conditions

```python
def shipping(total):
    if total >= 100:
        return 0
    elif total >= 50:
        return 5
    else:
        return 10

for t in (120, 60, 10):
    print(t, shipping(t))
```

```text
120 0
60 5
10 10
```

Branches are checked from top to bottom; the first with a true condition runs and the rest are skipped. So the order matters: for `120` the condition `>= 50` is also true, but it is never reached.

### Truthiness of values

A condition can hold any value, not only `True` and `False`. "Empty" and "zero" values count as false, the rest as true:

```python
for v in (0, 1, "", "a", [], [0], None, 0.0):
    print(repr(v), bool(v))
items = []
print("empty" if not items else "has items")
label = "free" if shipping(120) == 0 else "paid"
print(label, 5 < 7 < 10, 0 or "default", [] and 1)
```

```text
0 False
1 True
'' False
'a' True
[] False
[0] True
None False
0.0 False
empty
free True default []
```

### Walkthrough

- False: `0`, `0.0`, an empty string, empty collections, `None`. The list `[0]` is non-empty, so it is true.
- So emptiness is checked as `if not items`, not `if len(items) == 0`.
- `a if condition else b` is a conditional expression: the value is chosen inside an expression.
- Comparisons can be chained: `5 < 7 < 10`.
- `or` and `and` return one of the operands, not necessarily `True`/`False`: `0 or "default"` gives `"default"` — a technique for a default value. `[] and 1` returns `[]`.
- Logical operators are written as words: `and`, `or`, `not` (not `&&` and `||`).

## Pattern matching: `match`

`match` chooses a branch not only by value but by the **shape** of data, and extracts parts into variables at once.

```python
def handle(event):
    match event:
        case {"type": "order", "id": oid, "items": [first, *rest]}:
            return f"order {oid}: first={first}, more={len(rest)}"
        case {"type": "order", "id": oid}:
            return f"empty order {oid}"
        case ("refund", amount) if amount > 100:
            return f"big refund {amount}"
        case ("refund", amount):
            return f"refund {amount}"
        case "ping" | "pong":
            return "keepalive"
        case int(n):
            return f"number {n}"
        case _:
            return "unknown"

events = ({"type": "order", "id": 7, "items": ["mouse", "cable"]},
          {"type": "order", "id": 8}, ("refund", 500), ("refund", 20),
          "pong", 42, 3.5)
for e in events:
    print(handle(e))
```

```text
order 7: first=mouse, more=1
empty order 8
big refund 500
refund 20
keepalive
number 42
unknown
```

### Walkthrough

- The dictionary pattern `{"type": "order", ...}` matches if the dictionary has the listed keys with such values; extra keys are allowed. A name in a pattern (`oid`) is not a comparison but a binding: the value goes into a variable.
- `[first, *rest]` matches a list of at least one element. The event `{"type": "order", "id": 8}` without `items` falls through to the second branch.
- `if amount > 100` is a guard: the pattern matched, but the branch applies only if the condition is true. So `("refund", 20)` goes to the next branch.
- `"ping" | "pong"` are alternatives; `int(n)` matches an integer and binds it; `_` is "everything else".
- Branches are checked top to bottom, like in `if`. `3.5` is not an integer, so the result is `unknown`.

## Loops

### `for`

`for` iterates over elements of any collection or over the numeric sequence `range`:

```python
prices = {"mouse": 12.5, "keyboard": 30.0, "cable": 3.0}
for i, name in enumerate(prices, start=1):
    print(i, name)

names = ["mouse", "cable"]
qty = [3, 5]
for n, q in zip(names, qty):
    print(n, q * prices[n])
print(list(range(0, 10, 3)), list(range(5, 0, -2)))
```

```text
1 mouse
2 keyboard
3 cable
mouse 37.5
cable 15.0
[0, 3, 6, 9] [5, 3, 1]
```

- `enumerate` adds a number to each element — instead of a manual counter.
- `zip` walks several collections in parallel and stops at the shortest.
- `range(start, stop, step)` does not include `stop`. `range` does not create the whole list: numbers are produced one by one.
- Iterating a dictionary goes by keys by default; pairs are `.items()`.

### `while`

```python
count = 3
while count > 0:
    print(count)
    count -= 1
```

```text
3
2
1
```

The condition is checked before every pass. If the state inside the loop does not change, the loop is infinite. `while` is needed when the number of repetitions is unknown in advance (waiting, reading to the end of input); if a collection is iterated, `for` fits.

### `break`, `continue`, `else`

```python
for number in range(6):
    if number == 2:
        continue
    if number == 4:
        break
    print(number)

def find_cheap(limit):
    for name, price in prices.items():
        if price < limit:
            print("found", name)
            break
    else:
        print("nothing below", limit)

find_cheap(5)
find_cheap(1)
```

```text
0
1
3
found cable
nothing below 1
```

`continue` skips the rest of the current pass, `break` leaves the nearest loop. The loop's `else` branch runs if the loop ended **without** `break` — convenient for search: "found — leave, not found — report".

> A list being iterated by `for` cannot be changed without consequences: elements "shift" and some are skipped. A safe way is to iterate over a copy (`for x in nums[:]`) or build a new list.

## Functions

A function is a named block of code that takes arguments and returns a result.

```python
def add(left, right):
    return left + right

def log(msg):
    print(msg)

print(add(2, 3), log("hi"))
```

```text
hi
5 None
```

`hi` is printed first (the `log` call ran while the arguments of `print` were being evaluated), then `5 None`: a function without `return` returns `None`. `print` inside a function shows a value but does not return it — separately from `return`.

### Default, named and keyword-only parameters

```python
def price_with_tax(price, rate=0.2, *, round_to=2):
    return round(price * (1 + rate), round_to)

print(price_with_tax(100), price_with_tax(100, 0.1), price_with_tax(100, round_to=0))
try:
    price_with_tax(100, 0.1, 3)
except TypeError as e:
    print("TypeError:", e)
```

```text
120.0 110.0 120.0
TypeError: price_with_tax() takes from 1 to 2 positional arguments but 3 were given
```

- `rate=0.2` is a default value: if the argument is not passed, it is used.
- Everything after `*` is keyword-only: `round_to` cannot be passed by position, so a call with a third positional argument is rejected. This technique makes calls readable: `round_to=0` is clearer than a bare `0`.
- Named arguments can be passed in any order: `add(right=2, left=1)`.

### `*args` and `**kwargs`

```python
def total(*prices, **options):
    s = sum(prices)
    return s * (1 - options.get("discount", 0))

def add(left, right):
    return left + right

print(total(10, 20), total(10, 20, discount=0.5))
args = (1, 2)
kw = {"left": 5, "right": 6}
print(add(*args), add(**kw))
```

```text
30 15.0
3 11
```

`*prices` collects extra positional arguments into a tuple, `**options` named ones into a dictionary. In a call `*` and `**` work the other way: they unpack a tuple and a dictionary into arguments.

### Returning several values

```python
def min_max(values):
    return min(values), max(values)

lo, hi = min_max([3, 9, 1])
print(lo, hi, min_max([3, 9, 1]))
```

```text
1 9 (1, 9)
```

In fact a single tuple is returned, and `lo, hi = ...` is its unpacking (see [module 02](../02-types-and-data-structures/basics.en.md)).

### A danger: a mutable default value

```python
def bad(item, bucket=[]):
    bucket.append(item)
    return bucket

def good(item, bucket=None):
    if bucket is None:
        bucket = []
    bucket.append(item)
    return bucket

print(bad(1), bad(2))
print(good(1), good(2))
```

```text
[1, 2] [1, 2]
[1] [2]
```

The default value is evaluated **once**, when the function is declared. So the list `[]` in `bad` is the same object on every call, and data accumulates between calls; both results are the same list. In `good` a bucket is created on every call. The rule: a mutable default value is replaced with `None`.

## Scopes

A name is looked up in order: the function's local scope → enclosing functions → the module → built-in names (the LEGB rule: Local, Enclosing, Global, Built-in).

```python
rate = 0.2

def with_global(p):
    return p * (1 + rate)

def shadow(p):
    rate = 0.5
    return p * (1 + rate)

def broken():
    rate += 1

def counter():
    n = 0
    def inc():
        nonlocal n
        n += 1
        return n
    return inc

print(with_global(100), shadow(100), rate)
try:
    broken()
except UnboundLocalError as e:
    print("UnboundLocalError:", e)
c = counter()
print(c(), c())
```

```text
120.0 150.0 0.2
UnboundLocalError: cannot access local variable 'rate' where it is not associated with a value
1 2
```

### Walkthrough

- `with_global` only reads `rate` — the global one is used. `shadow` assigns `rate` inside the function: a new local variable appears, the global one does not change (`0.2` at the end).
- In `broken` the assignment `rate += 1` makes `rate` local for the whole function, and reading it before the assignment is impossible — hence `UnboundLocalError`.
- `nonlocal n` lets an inner function change a variable of the enclosing one. This is how closures work (more in [module 10](../10-decorators-and-closures/overview.en.md)). The `global` keyword does the same for module variables, but it is usually better to pass values as parameters and return the result.

## Docstrings and `lambda`

A string in triple quotes right after `def` is the function's documentation; it is available through `help(f)` and `f.__doc__`. A short function of one expression can be written as a `lambda`:

```python
def f(x):
    """Return x squared."""
    return x * x

sq = lambda x: x * x
print(f.__doc__, f.__name__)
print(sq(4), sorted(["bb", "a", "ccc"], key=lambda s: -len(s)))
```

```text
Return x squared. f
16 ['ccc', 'bb', 'a']
```

`lambda` is handy as a small argument (`key=`), but named functions read better if the logic is more than one expression.

## When to use what

| Task | Construct | Why |
|---|---|---|
| choose from two or three options by condition | `if`/`elif`/`else` | straightforward |
| take data apart by shape (an event, a command, a tuple) | `match` | extracts parts at once |
| iterate a known collection | `for` | no manual counter |
| repeat until an event happens | `while` | the number of passes is unknown |
| find the first matching element | `for` + `break` + `else` | distinguishes "found" from "not found" |
| a small transformation in an argument | `lambda` | short |

Comparison with other languages: Python's `match` is wider than `switch` in C# and JavaScript — it takes structures apart rather than only comparing values; in C# it is close in capability to the `switch` expression with patterns (see [C#](../../../csharp/overview.en.md)). Python has no `do … while` loop.

## Common beginner mistakes

- ❌ `&&`, `||`, `!` → ✅ `and`, `or`, `not`.
- ❌ A forgotten colon or wrong indentation → ✅ after `if`, `for`, `def` — a colon and a 4-space indent.
- ❌ Changing a list during iteration → ✅ iterate a copy or build a new list.
- ❌ `def f(x, items=[])` → ✅ `items=None` and create the list inside.
- ❌ `x = f()` for a function that only prints → ✅ distinguish `print` from `return`.
- ❌ Assigning to a global variable inside a function without `global` → ✅ return the value from the function.

## Try it yourself

1. Add a branch "for a total ≥ 500 shipping 0 and a gift" to `shipping`. Where in the `elif` chain must it stand, and why?
2. What will `for i in range(3): print(i)` print with `else: print("done")` after the loop? And if `break` is added at `i == 1`?
3. What will `bad(3)` return after the two calls `bad(1)`, `bad(2)` from the example?
4. How to change `price_with_tax` so that `round_to` can also be passed by position?

<details>
<summary>Answers</summary>

1. Before the `>= 100` branch: conditions are checked top to bottom, and the value 500 satisfies `>= 100` too; the narrower condition must stand before the wider one.
2. `0 1 2 done` will print. If `break` at `i == 1` stands before `print`: `0` prints, then the loop exits without `done`.
3. `[1, 2, 3]`: the list is shared, and all calls append to it.
4. Remove `*` from the declaration: `def price_with_tax(price, rate=0.2, round_to=2)`; then a third positional argument becomes `round_to`.

</details>

## Summary

- Conditions are checked top to bottom; `0`, empty values and `None` are false.
- `match` takes data apart by shape and extracts parts into variables.
- `for` iterates collections, `while` repeats until an event; `break`, `continue` and `else` control a loop.
- Functions take positional, named, `*args` and `**kwargs` and return one value (a tuple if needed).
- Mutable defaults are replaced with `None`; scope is looked up by LEGB.

**Next:** functions and data have to be spread over files: as the shop grows, everything in one file is inconvenient. The [next module](../04-modules-and-packages/basics.en.md) explains how to split code into modules and packages and how `import` works.

## Related materials

- Prerequisites: [02 · Types and data structures](../02-types-and-data-structures/overview.en.md).
- Next: [advanced theory](advanced.en.md).
- Next module: [04 · Modules and packages](../04-modules-and-packages/overview.en.md).
- Closures and decorators: [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md).

## Sources

- [Python control flow tutorial](https://docs.python.org/3/tutorial/controlflow.html)
- [Python compound statements](https://docs.python.org/3/reference/compound_stmts.html)
- [PEP 636 — Structural pattern matching: tutorial](https://peps.python.org/pep-0636/)
