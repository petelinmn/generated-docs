---
title: "Types and data structures: basics"
lang: en
track: python
kind: module
doc: basics
slug: 02-types-and-data-structures
part: 1
tags: [types, list, tuple, dict, set, mutability, references, str]
versions: "Python 3.12+ (examples run on 3.13)"
status: verified
updated: 2027-01-02
---

# Types and data structures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Environment and tools](../01-environment/overview.en.md) · **Time:** ~2.5 h

## What this module is about

[Module 01](../01-environment/basics.en.md) set up the environment and ran the `shop` package, which summed a list of prices. A list is the first data structure, but any shop program stores more: product names, stock quantities, order lines, unique categories. This module explains what "bricks" data is made of in Python and how to pick a suitable one.

By the end of the module the reader can:

- name the main built-in types and tell mutable from immutable;
- work with a list, a tuple, a dictionary, a set and a string;
- explain how equality differs from identity and why assignment does not copy data;
- choose a structure for a task by the way its elements are accessed.

## How data is organised in Python

An analogy: a variable is not a box with contents but a tag on a thing. The thing (an object) lives on its own, and several tags can be attached to it. The assignment `b = a` attaches a second tag to the same thing rather than making a copy. If the thing can be changed (a list), the change is visible through any tag; if not (a number, a string, a tuple), a "change" creates a new thing and the tag moves to it.

```mermaid
flowchart LR
    a["a"] --> L["list [1, 2, 3]"]
    b["b = a"] --> L
    c["c = a.copy()"] --> L2["another list [1, 2, 3]"]
```

Every object has three properties: a **type** (what it is), a **value** (what is inside) and an **identity** (a memory address, `id()`). The type determines which operations are available.

```python
values = [42, 3.14, 1 + 2j, "hello", True, None]
for value in values:
    print(repr(value), type(value).__name__)
```

```text
42 int
3.14 float
(1+2j) complex
'hello' str
True bool
None NoneType
```

`bool` is a subtype of `int`: `True + True` equals `2`. The absence of a value is denoted by the single object `None`.

| Type | Example | Mutable | Order | Repeats |
|---|---|---|---|---|
| `int`, `float`, `bool` | `42`, `3.14` | no | — | — |
| `str` | `"abc"` | no | yes | yes |
| `tuple` | `(1, 2)` | no | yes | yes |
| `list` | `[1, 2]` | yes | yes | yes |
| `dict` | `{"a": 1}` | yes | insertion order | keys are unique |
| `set` | `{1, 2}` | yes | no | no |

## Numbers

```python
from decimal import Decimal

print(7 / 2, 7 // 2, -7 // 2, 7 % 2, -7 % 2, 2 ** 10)
print(0.1 + 0.2, 0.1 + 0.2 == 0.3)
print(Decimal("0.1") + Decimal("0.2") == Decimal("0.3"))
print(10 ** 30, type(10 ** 30).__name__)
print(round(2.5), round(3.5), int(-2.7))
```

```text
3.5 3 -4 1 1 1024
0.30000000000000004 False
True
1000000000000000000000000000000 int
2 4 -2
```

### Walkthrough

- `/` always gives a `float`. `//` is division rounding down (towards minus infinity): `-7 // 2` is `-4`, not `-3`. `%` is the remainder, consistent with `//`.
- `int` is not limited in size: `10 ** 30` is computed exactly.
- `float` stores a number in binary form, so `0.1 + 0.2` does not equal `0.3`. For money `Decimal` is used (exact decimal arithmetic), with strings passed to the constructor.
- `round` rounds "to even": `round(2.5)` is `2`, `round(3.5)` is `4`. `int()` drops the fractional part.
- An underscore in a literal (`1_000_000`) makes long numbers readable.

## Strings

A string (`str`) is an immutable sequence of Unicode characters.

```python
name, qty, price = "Mouse", 3, 12.5
print(f"{name}: {qty} x {price:.2f} = {qty * price:>8.2f}")

text = "Python"
print(text.lower(), len(text), text[0], text[-1], text[1:4], text[::-1])
print("  a, b ,c ".strip().split(","))
print(", ".join(["x", "y", "z"]), "py" in text.lower(), text.replace("P", "J"))
try:
    text[0] = "J"
except TypeError as e:
    print("TypeError:", e)
```

```text
Mouse: 3 x 12.50 =    37.50
python 6 P n yth nohtyP
['a', ' b ', 'c']
x, y, z True Jython
TypeError: 'str' object does not support item assignment
```

### Walkthrough

- An f-string (`f"..."`) substitutes values of expressions in braces; after the colon comes the format: `.2f` is two digits after the point, `>8` is right alignment in a field of width 8.
- Index `-1` is the last element. The slice `[1:4]` takes indices 1, 2, 3 (the right boundary is not included), `[::-1]` reverses.
- String methods return a new string: `replace` did not change `text`. The assignment `text[0] = "J"` is forbidden — hence the `TypeError`.
- `split` splits by a separator, `join` assembles back; `strip` removes whitespace at the edges.

## List

`list` is an ordered mutable sequence: the main container for a set of elements of one kind.

```python
order = ["mouse", "keyboard"]
order.append("monitor")
order.insert(1, "cable")
print(order, order[0], order[-1], order[1:3])
print(order.pop())
order.remove("cable")
print(order, len(order), "mouse" in order)

nums = [3, 1, 2]
print(nums.sort(), nums)
print(sorted([3, 1, 2], reverse=True))
```

```text
['mouse', 'cable', 'keyboard', 'monitor'] mouse monitor ['cable', 'keyboard']
monitor
['mouse', 'keyboard'] 2 True
None [1, 2, 3]
[3, 2, 1]
```

### Walkthrough

- `append` adds to the end, `insert(i, x)` to position `i`, `pop()` removes and returns the last element, `remove(x)` removes the first occurrence of a value.
- The `sort()` method sorts the list in place and returns `None` — hence `None` in the output. The `sorted()` function returns a new list and does not change the original. A common mistake is `nums = nums.sort()`: the variable becomes `None`.
- The `in` operation walks the list and is slow for large sizes: searching a list of a million elements looks at them one by one.

## Tuple

`tuple` is an ordered immutable sequence. It suits a record of several fields that together describe one value: a point, a "product — quantity" pair, a function result with several values.

```python
point = (10, 20)
x, y = point
print(x, y, point + (30,))

first, *rest = [1, 2, 3, 4]
print(first, rest)
try:
    point[0] = 1
except TypeError as e:
    print("TypeError:", e)
```

```text
10 20 (10, 20, 30)
1 [2, 3, 4]
TypeError: 'tuple' object does not support item assignment
```

The assignment `x, y = point` is unpacking: elements are laid out into variables. The star collects the "rest" into a list. A one-element tuple is written with a comma: `(30,)`; without the comma it is just a number in parentheses.

## Dictionary

`dict` stores "key — value" pairs and finds a value by key in nearly constant time without looking through all pairs. It is the main tool for data that is looked up by name or identifier.

```python
stock = {"mouse": 10, "keyboard": 4}
print(stock["mouse"], stock.get("monitor", 0))
stock["monitor"] = 2
stock["mouse"] -= 1
for k, v in stock.items():
    print(k, v)
print(list(stock), list(stock.values()), "cable" in stock)
try:
    stock["cable"]
except KeyError as e:
    print("KeyError:", e)
print(stock.setdefault("cable", 7), {"x": 1} | {"y": 2})
```

```text
10 0
mouse 9
keyboard 4
monitor 2
['mouse', 'keyboard', 'monitor'] [9, 4, 2] False
KeyError: 'cable'
7 {'x': 1, 'y': 2}
```

### Walkthrough

- `stock["x"]` for a missing key raises `KeyError`; `stock.get("x", 0)` returns a default value. Checking presence is `"x" in stock` (by keys).
- A dictionary keeps insertion order; `list(stock)` gives the keys.
- `setdefault(k, v)` returns the value, and if the key is absent it first writes `v`. `|` merges two dictionaries into a new one.
- Only a hashable object can be a key — one that cannot be changed: a string, a number, a tuple of such values. A list as a key gives `TypeError: unhashable type: 'list'`.

## Set

`set` is an unordered collection of unique elements. Membership checking is almost instant, like dictionary keys.

```python
s = {3, 1, 2, 2}
s.add(4)
print(sorted(s), {1, 2, 3} & {3, 4}, {1, 2} | {5}, {1, 2, 3} - {2})
print(len(set([1, 1, 2, 3, 3])), type({}), type(set()))
```

```text
[1, 2, 3, 4] {3} {1, 2, 5} {1, 3}
3 <class 'dict'> <class 'set'>
```

Operators: `&` is intersection, `|` union, `-` difference. An empty set is created with `set()`: `{}` is an empty dictionary. Typical uses: remove repeats (`set(items)`), check whether an element is in an allowed set.

## References, copies and identity

```python
import copy

a = [1, 2]
b = a
b.append(3)
print(a, b, a is b)

c = a.copy()
c.append(4)
print(a, c, a is c)

nested = [[1], [2]]
shallow = nested.copy()
shallow[0].append(99)
print(nested, shallow)

deep = copy.deepcopy(nested)
deep[0].append(5)
print(nested, deep)

t = ([1], 2)
t[0].append(7)
print(t)
```

```text
[1, 2, 3] [1, 2, 3] True
[1, 2, 3] [1, 2, 3, 4] False
[[1, 99], [2]] [[1, 99], [2]]
[[1, 99], [2]] [[1, 99, 5], [2]]
([1, 7], 2)
```

### Walkthrough

- The first pair of lines: `b = a` is a second tag on the same list, so an `append` through `b` is visible in `a`; `a is b` is `True`.
- `a.copy()` creates a new list: changes to `c` do not touch `a`.
- But `copy()` is a shallow copy: inner lists remain shared. Appending `99` to an inner list is visible in both `nested` and `shallow`.
- `copy.deepcopy` copies nested data recursively: now `deep` is independent.
- A tuple is immutable in the sense "the set of references does not change", but if a list lies inside, it can be changed: `([1, 7], 2)`.
- `==` compares values, `is` compares identity. `None` is checked with `is None` because there is only one `None` in a program.

## How to choose a structure

The starting question is how the program will access the data.

| Task | Structure | Why |
|---|---|---|
| order lines in order of addition | `list` | order, repeats, mutability |
| coordinates, a "key — value" pair, returning several values | `tuple` | a fixed set of fields, immutability |
| stock by article | `dict` | fast lookup by key |
| unique categories, admission check | `set` | uniqueness, fast `in` check |
| text, identifiers | `str` | an immutable sequence of characters |

Running example: a shop order can be represented by a dictionary `{"id": 1, "items": ["mouse", "cable"], "tags": {"gift"}}`. The identifier and fields are a dictionary, the lines a list, the labels without repeats a set. The type is chosen by the operations needed most often, not by habit.

### Comparison with analogues from other languages

| Criterion | Python `list` | C# array `T[]` / `List<T>` | JavaScript `Array` |
|---|---|---|---|
| element types | any, can be mixed | one type | any |
| size | changes | an array is fixed, `List<T>` changes | changes |
| type checking | at run time | at compile time | at run time |

A Python dictionary corresponds to `Dictionary<K,V>` in C# and `Map`/an object in JavaScript; a set to `HashSet<T>` and `Set`. More on the C# type system is in the [C#](../../../csharp/overview.en.md) track.

## Common beginner mistakes

- ❌ `if value == None` → ✅ `if value is None`.
- ❌ Comparing contents with `is` → ✅ `==` for values, `is` for identity.
- ❌ `nums = nums.sort()` → ✅ `nums.sort()` or `nums = sorted(nums)`.
- ❌ A list as a dictionary key → ✅ a tuple or another hashable structure.
- ❌ Thinking `b = a` copies a list → ✅ `a.copy()` or `copy.deepcopy(a)` for nested structures.
- ❌ `{}` for an empty set → ✅ `set()`.
- ❌ Expecting an order of set elements → ✅ for order use a list or a dictionary.

## Try it yourself

1. What does `print(sorted({3, 1, 2}), list({"b": 1, "a": 2}))` print?
2. In the `nested` example replace `nested.copy()` with `[row.copy() for row in nested]`. Will `nested` change after `shallow[0].append(99)`?
3. How to count how many unique products are in the list `["mouse", "cable", "mouse"]`?
4. What happens on `stock["mouse"] += 1` if the key `"mouse"` is not in the dictionary?

<details>
<summary>Answers</summary>

1. `[1, 2, 3] ['b', 'a']`: `sorted` returned a list, and a dictionary keeps insertion order.
2. No: now every inner list is copied, and `nested` remains `[[1], [2]]` — the copy became independent on two levels.
3. `len(set(["mouse", "cable", "mouse"]))` — `2`.
4. `KeyError`: the operation reads the value before adding. For counters use `stock.get("mouse", 0) + 1` or `collections.defaultdict`.

</details>

## Summary

- A variable is a tag on an object; assignment copies a reference, not data.
- Immutable types: numbers, `str`, `tuple`; mutable: `list`, `dict`, `set`.
- A list is an ordered collection, a tuple a fixed-shape record, a dictionary lookup by key, a set uniqueness and fast checking.
- `==` compares values, `is` identity; `None` is checked with `is`.
- A copy can be shallow (`copy()`) or deep (`copy.deepcopy`).

**Next:** the data exists, but the program only stores it so far. In the [next module](../03-control-flow-and-functions/basics.en.md) data starts being processed: conditions, loops and functions that turn structures into a result.

## Related materials

- Prerequisites: [01 · Environment and tools](../01-environment/overview.en.md).
- Next: [advanced theory](advanced.en.md).
- Next module: [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md).
- Comparison with another language: [C#](../../../csharp/overview.en.md).

## Sources

- [Python built-in types](https://docs.python.org/3/library/stdtypes.html)
- [Python data structures](https://docs.python.org/3/tutorial/datastructures.html)
- [decimal — Decimal fixed-point arithmetic](https://docs.python.org/3/library/decimal.html)
- [copy — shallow and deep copy operations](https://docs.python.org/3/library/copy.html)
