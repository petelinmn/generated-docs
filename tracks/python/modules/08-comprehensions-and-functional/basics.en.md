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
updated: 2026-12-04
---

# Comprehensions and functional style: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · Control flow and functions](../03-control-flow-and-functions/basics.en.md) and [07 · Iterators and generators](../07-iterators-and-generators/basics.en.md). The examples were run on Python 3.15.2.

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

## Common mistakes

- A comprehension for side effects: `[print(x) for x in xs]` — builds a useless list.
- A comprehension that is too long, in one line with several conditions.
- `list(map(lambda x: …, xs))` where a comprehension is simpler.
- Mixing up the position of an `if` filter and a conditional expression.

## Related materials

- [Advanced theory](advanced.en.md): nested comprehensions, `functools`, `operator`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.en.md) — `Select`/`Where` versus comprehensions

## Sources

- [Python Tutorial: List Comprehensions](https://docs.python.org/3/tutorial/datastructures.html#list-comprehensions)
- [Displays for lists, sets and dictionaries](https://docs.python.org/3/reference/expressions.html#displays-for-lists-sets-and-dictionaries)
- [Lambdas](https://docs.python.org/3/reference/expressions.html#lambda)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
