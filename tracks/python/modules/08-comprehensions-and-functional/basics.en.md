---
title: "Comprehensions and functional style: basics"
lang: en
track: python
kind: module
doc: basics
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Comprehensions and functional style: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md), [07 · Iterators and generators](../07-iterators-and-generators/basics.en.md) · **Time:** ~2 h

## What this module is about

Most data-processing code looks the same: walk a collection, select suitable elements, transform them and collect the result. A `for` loop with `append` copes but takes five lines where the idea fits in one. The module shows how to write such transformations briefly and readably: comprehensions, functions as values and a few standard helpers.

By the end of the module the reader can:

- write list, dictionary and set comprehensions, including with a condition and nested loops;
- sort and find a maximum by key through `key=` and `lambda`;
- pass functions as arguments and use `map`, `filter`, `any`, `all`, `next`;
- fix part of the arguments with `functools.partial` and understand when a comprehension is better than a loop.

## How comprehensions work

An analogy: a comprehension is a factory conveyor. Raw material (the source collection) moves along the belt, an inspector (`if`) rejects the unfit, a machine (the expression) transforms the rest and at the end everything is collected into a box of the needed kind: a list, a dictionary or a set.

```mermaid
flowchart LR
    S["source collection"] --> F{"if condition"}
    F -- no --> X["discarded"]
    F -- yes --> T["expression: transformation"]
    T --> C["result: list / dict / set"]
```

Definitions:

- **Comprehension** — an expression that builds a collection from another collection.
- **Higher-order function** — a function that takes or returns functions.
- **Anonymous function (lambda)** — a function without a name, consisting of one expression.


## List comprehensions

```python
nums = [3, -1, 4, -1, 5, 9]

squares = [n * n for n in nums]
positive = [n for n in nums if n > 0]               # filter
signs = ["+" if n > 0 else "-" for n in nums]       # transform with a condition

print(squares)
print(positive)
print(signs)
```

```text
[9, 1, 16, 1, 25, 81]
[3, 4, 5, 9]
['+', '-', '+', '-', '+', '+']
```

The form: `[expression for item in iterable if condition]`. The `if` filter goes at the end; a conditional `a if c else b` is part of the expression, so it goes before `for`.

A comprehension is a shorthand for a loop:

```python
words = ["apple", "Bob", "cat", "Dune"]

result = []
for w in words:
    if w[0].isupper():
        result.append(w.lower())

print(result, [w.lower() for w in words if w[0].isupper()])
```

```text
['bob', 'dune'] ['bob', 'dune']
```

## Dict and set comprehensions

```python
prices = {"pen": 1.5, "book": 12.0, "lamp": 30.0}

with_tax = {name: round(p * 1.2, 2) for name, p in prices.items()}
cheap = {name for name, p in prices.items() if p < 20}
inverted = {p: name for name, p in prices.items()}
lengths = {len(w) for w in ["a", "bb", "cc", "ddd"]}

print(with_tax)
print(sorted(cheap), inverted[30.0], lengths)
```

```text
{'pen': 1.8, 'book': 14.4, 'lamp': 36.0}
['book', 'pen'] lamp {1, 2, 3}
```

| Syntax | Result |
|---|---|
| `[x for x in it]` | `list` |
| `{k: v for … in it}` | `dict` |
| `{x for x in it}` | `set` |
| `(x for x in it)` | a generator ([07 · Iterators and generators](../07-iterators-and-generators/basics.en.md#generator-expressions)) |

There is no "tuple comprehension": `tuple(x for x in it)`.

## lambda and key

```python
users = [("ann", 31), ("bob", 25), ("eve", 40)]

print(sorted(users, key=lambda u: u[1]))                 # by age
print(max(users, key=lambda u: u[1])[0])
print(sorted(["b", "C", "a"]), sorted(["b", "C", "a"], key=str.lower))

double = lambda x: x * 2        # works, but a def with a name is better
print(double(21))
```

```text
[('bob', 25), ('ann', 31), ('eve', 40)]
eve
['C', 'a', 'b'] ['a', 'b', 'C']
42
```

`lambda arguments: expression` is an anonymous function of one expression. Its main use is the `key` parameter of `sorted`, `min`, `max`, `list.sort`: the function returns what to compare by. Do not assign a `lambda` to a variable — use `def`, so the function has a name in a traceback.

Sorting by several fields — a tuple in the key:

```python
people = [("bob", 25), ("ann", 31), ("eve", 25)]
print(sorted(people, key=lambda p: (p[1], p[0])))        # age, then name
print(sorted(people, key=lambda p: (-p[1], p[0])))       # age descending
```

```text
[('bob', 25), ('eve', 25), ('ann', 31)]
[('ann', 31), ('bob', 25), ('eve', 25)]
```

## map and filter

```python
nums = ["1", "2", "x", "4"]

print(list(map(str.upper, ["a", "b"])))
digits = filter(str.isdigit, nums)          # lazy iterator
print(list(map(int, digits)))
print([int(n) for n in nums if n.isdigit()])  # the same, usually more readable
```

```text
['A', 'B']
[1, 2, 4]
[1, 2, 4]
```

`map(f, it)` and `filter(f, it)` return lazy iterators. With a ready-made function (`int`, `str.upper`) they are short; with a `lambda` a comprehension is usually clearer.

## Functions as values

```python
def shout(text: str) -> str:
    return text.upper() + "!"


def whisper(text: str) -> str:
    return text.lower() + "..."


def greet(style, name: str) -> str:     # a function is a value: pass it around
    return style(f"hello, {name}")


for style in (shout, whisper):
    print(greet(style, "Ann"))
print(shout.__name__, callable(shout))
```

```text
HELLO, ANN!
hello, ann...
shout True
```

A function can be passed, returned, put into a list or a dict. A function that takes or returns functions is a **higher-order function** (`sorted`, `map`, `greet`).

## any, all and next

```python
orders = [{"id": 1, "paid": True}, {"id": 2, "paid": False}, {"id": 3, "paid": True}]

print(all(o["paid"] for o in orders), any(not o["paid"] for o in orders))
unpaid = next((o["id"] for o in orders if not o["paid"]), None)   # first match or None
print(unpaid)
```

```text
False True
2
```

`next(generator, default)` is the idiom "the first match or a default value".

## A scenario: an orders report

The source data are orders with lines `(name, price, quantity)`. Needed: the total of each order, paid amounts by customer, a list of products, the top order.

```python
from collections import defaultdict
from operator import itemgetter

orders = [
    {"id": 1, "customer": "ann", "items": [("mouse", 12.5, 2), ("cable", 3.0, 1)], "paid": True},
    {"id": 2, "customer": "bob", "items": [("monitor", 150.0, 1)], "paid": False},
    {"id": 3, "customer": "ann", "items": [("cable", 3.0, 4)], "paid": True},
]


def order_total(o):
    return sum(p * q for _, p, q in o["items"])


totals = {o["id"]: order_total(o) for o in orders}
print(totals)

paid_by_customer = defaultdict(float)
for o in orders:
    if o["paid"]:
        paid_by_customer[o["customer"]] += order_total(o)
print(dict(paid_by_customer))

all_names = [name for o in orders for name, _, _ in o["items"]]
print(all_names, sorted(set(all_names)))

top = sorted(orders, key=order_total, reverse=True)[0]["id"]
print(top, sorted(orders, key=itemgetter("customer", "id"))[0]["id"])
```

```text
{1: 28.0, 2: 150.0, 3: 12.0}
{'ann': 40.0}
['mouse', 'cable', 'monitor', 'cable'] ['cable', 'monitor', 'mouse']
2 1
```

### Walkthrough

- `order_total` uses a generator expression inside `sum`: no intermediate list is created.
- The dictionary comprehension `{o["id"]: order_total(o) for o in orders}` is one pass; key and value are computed together.
- For summing by groups a loop with `defaultdict` is clearer than a comprehension: accumulating state fits an expression badly. Choose a comprehension when the result is a direct mapping or filtering of source data, and a loop when accumulation is needed.
- The nested comprehension `for o in orders for name, _, _ in o["items"]` reads left to right just like two nested loops: the outer loop comes first. The result is a flat list of names.
- `sorted(orders, key=order_total, reverse=True)` takes a function as a value; `itemgetter("customer", "id")` returns a function that extracts a tuple of fields — it replaces `lambda` for simple key access.

## Nested comprehensions and the `:=` operator

```python
pairs = [(a, b) for a in "xy" for b in (1, 2)]
matrix = [[1, 2], [3, 4]]
transposed = [[row[i] for row in matrix] for i in range(2)]
print(pairs)
print(transposed)

if (n := len(orders)) > 2:
    print("many orders:", n)
print([y for x in range(5) if (y := x * x) > 3])
```

```text
[('x', 1), ('x', 2), ('y', 1), ('y', 2)]
[[1, 3], [2, 4]]
many orders: 3
[4, 9, 16]
```

Two `for` in a row give the Cartesian product of pairs. A comprehension inside a comprehension transposes a matrix. The "walrus" operator `:=` assigns a value inside an expression: `y := x * x` is computed once and used both in the condition and in the result. More than two levels of nesting read badly — then a loop or a helper function is better.

## Fixing arguments: `functools.partial` and `reduce`

```python
from functools import partial, reduce


def add_tax(rate, price):
    return round(price * (1 + rate), 2)


vat20 = partial(add_tax, 0.2)
print(vat20(100), list(map(vat20, [10, 20])))
print(reduce(lambda acc, x: acc + x, [1, 2, 3, 4], 0), sum([1, 2, 3, 4]))
```

```text
120.0 [12.0, 24.0]
10 10
```

`partial(f, a)` creates a new function with the first argument already substituted: `vat20` is "tax 20 %" to pass to `map`. `reduce` folds a sequence into one value, but there are ready `sum` and `max` for a sum and a maximum, so `reduce` is rarely needed.

## Sorting: stability and composite keys

`sorted` is **stable**: elements with equal keys keep their original order. This allows sorting in several passes: first by the secondary attribute, then by the main one.

```python
rows = [("pen", "office", 1.5), ("cable", "tech", 3.0), ("lamp", "home", 30.0),
        ("mouse", "tech", 12.5), ("desk", "home", 90.0)]

by_price = sorted(rows, key=lambda r: r[2])
by_cat = sorted(by_price, key=lambda r: r[1])
print([r[0] for r in by_cat])
print(sorted(rows, key=lambda r: (r[1], -r[2]))[:2])

nums = [5, -3, 2, -8]
print(sorted(nums), sorted(nums, key=abs), max(nums, key=abs), min(nums, key=abs))
print(sorted(["b", "A", "c"], key=str.lower, reverse=True))
```

```text
['lamp', 'desk', 'pen', 'cable', 'mouse']
[('desk', 'home', 90.0), ('lamp', 'home', 30.0)]
[-8, -3, 2, 5] [2, -3, 5, -8] -8 2
['c', 'b', 'A']
```

### Walkthrough

- First sorting by price, then by category: inside each category products stayed ordered by price (`lamp` is cheaper than `desk`, `cable` than `mouse`), because the second sort does not change the order of equal elements.
- The composite key `(r[1], -r[2])` sorts by category ascending and, inside it, by price descending: the minus sign "flips" the number. This cannot be done for strings — two passes or `reverse=True` on the last one are used for them.
- `key=abs` sorts by absolute value but returns the original elements (with their sign): `key` only computes what to compare by.
- `reverse=True` reverses the order, while equal elements keep their original relative order.

## Readability over brevity

A comprehension is good while it reads like a sentence: "for each order take its total". As soon as several conditions, nested loops and side variables appear, it turns into a puzzle:

```python
bad = [(x, y) for x in range(4) for y in range(4) if x != y if (x + y) % 2 == 0 if x < y]


def good():
    result = []
    for x in range(4):
        for y in range(x + 1, 4):
            if (x + y) % 2 == 0:
                result.append((x, y))
    return result


print(bad)
print(good() == bad)
```

```text
[(0, 2), (1, 3)]
True
```

Both notations give the same result, but the second shows at once that `y` starts at `x + 1` (so the checks `x != y` and `x < y` are redundant). Practical rules:

- one comprehension — no more than one or two conditions and two `for`s;
- if a comment has to be invented for a comprehension, a loop or a named helper function is better;
- do not write a comprehension for a side effect: `[print(x) for x in xs]` creates a useless list — an ordinary `for` is needed here;
- empty collections in `max` and `min` raise an error: the safe form is `max(items, default=None)`.

## Closure traps and the scope of comprehensions

```python
fns = [lambda: i for i in range(3)]
print([f() for f in fns])
fns2 = [lambda i=i: i for i in range(3)]
print([f() for f in fns2])
x = 10
print([x for x in range(3)], x)
```

```text
[2, 2, 2]
[0, 1, 2]
10
```

- All `lambda`s in the first list read the variable `i` at call time, not at creation; by then the loop has ended and `i == 2`. The value is fixed with a default argument (`i=i`).
- A comprehension's variable lives only inside it: the outer `x` stayed `10`, the comprehension did not "leak" out.

## When to use what

| Task | Choice | Why |
|---|---|---|
| transform and/or filter a collection | a comprehension | shorter and more readable than a loop |
| accumulation, counters, several results per pass | a `for` loop | state is easier to keep explicitly |
| a ready function without `lambda` | `map(int, items)` | brief |
| simple sorting or finding a maximum | `key=` with `lambda` or `itemgetter` | one function instead of comparison code |
| a lazy pipeline over a large stream | a generator expression | creates no list |
| the first matching value | `next(expression, None)` | stops at the first |
| check a condition for all/at least one | `all` / `any` | reads like a phrase |

Comparison with other languages: Python comprehensions correspond to `Select`/`Where` in LINQ ([C#](../../../csharp/modules/07-linq/basics.en.md)) and `map`/`filter` chains in JavaScript. The difference: in Python a comprehension is usually chosen rather than a method chain, and the result is a real collection, not a deferred query (laziness is enabled by a generator expression).

## Try it yourself

1. Rewrite `totals` with a `for` loop and compare with the comprehension. Which is clearer?
2. How to get a dictionary "customer → number of orders" from `orders`?
3. What does `[x for x in range(5) if x % 2 if x > 1]` print?
4. Why does `all([])` return `True` and `any([])` return `False`?

<details>
<summary>Answers</summary>

1. The loop: `totals = {}` and `totals[o["id"]] = order_total(o)` in `for` — the same result in three lines. The comprehension is shorter; the choice is a matter of readability.
2. `{c: sum(1 for o in orders if o["customer"] == c) for c in {o["customer"] for o in orders}}` gives `{'ann': 2, 'bob': 1}`; for large data `collections.Counter(o["customer"] for o in orders)` is clearer.
3. `[3]`: two `if`s in a row work as `and`: odd and greater than 1 are needed; in the range 0–4 that is only `3`.
4. `all` checks "there is no violator" — true for an empty sequence; `any` looks for "there is at least one matching" — an empty one has none.

</details>

## Common mistakes

- A comprehension for side effects: `[print(x) for x in xs]` — builds a useless list.
- A comprehension that is too long, in one line with several conditions.
- `list(map(lambda x: …, xs))` where a comprehension is simpler.
- Mixing up the position of an `if` filter and a conditional expression.

## Summary

- A comprehension builds a `list`, `dict` or `set` from another collection: `[expression for x in it if condition]`.
- For accumulating state and several results per pass a loop is better.
- Functions are values: they are passed to `sorted`, `max`, `map`, `filter` through `key=`; `partial` fixes part of the arguments.
- `any`, `all`, `next(…, default)` express checks and finding the first match without an explicit loop.
- A comprehension's variable does not leak out; values in `lambda` are read at call time.

**Next:** functions can be not only passed but also wrapped by other functions, adding behaviour (logging, caching, checks). [Module 10](../10-decorators-and-closures/overview.en.md) explains closures and decorators; first [module 09](../09-type-hints/basics.en.md) covers type annotations that describe which values such functions accept and return.

## Related materials

- [Advanced theory](advanced.en.md): nested comprehensions, `functools`, `operator`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.en.md) — `Select`/`Where` versus comprehensions

## Sources

- [Python Tutorial: List Comprehensions](https://docs.python.org/3/tutorial/datastructures.html#list-comprehensions)
- [Displays for lists, sets and dictionaries](https://docs.python.org/3/reference/expressions.html#displays-for-lists-sets-and-dictionaries)
- [Lambdas](https://docs.python.org/3/reference/expressions.html#lambda)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
