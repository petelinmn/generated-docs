---
title: "Types and data structures: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 02-types-and-data-structures
part: 1
tags: [mutability, shallow-copy, deep-copy, identity, equality, hashable]
versions: "Python 3.12+ (examples: 3.15)"
status: verified
updated: 2027-01-02
---

# Types and data structures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

This builds on [basics](basics.en.md), where types, references and copies are already explained. Here are the techniques that make code shorter and faster: slices, sorting by a key, the `collections` module, money, text and bytes.

## Slices as an editing tool

A slice to the right of `=` reads a part of a list, to the left it replaces that part:

```python
stock = ["mouse", "cable", "monitor", "desk", "lamp"]
print(stock[1:3], stock[:2], stock[-2:], stock[::2])
stock[1:3] = ["hub"]            # replace a range: the length may change
print(stock)
del stock[-1]
print(stock, stock[10:20])      # a slice never raises IndexError
```

```text
['cable', 'monitor'] ['mouse', 'cable'] ['desk', 'lamp'] ['mouse', 'monitor', 'lamp']
['mouse', 'hub', 'desk', 'lamp']
['mouse', 'hub', 'desk'] []
```

The replacement does not have to match the slice in length: one element took the place of two. A slice out of range returns an empty list, while an index out of range raises `IndexError`.

## Sorting by a key

The `key` parameter takes a function that returns the value to compare for each element:

```python
orders = [("Ann", 30), ("Bob", 50), ("Cid", 30), ("Dan", 50)]
by_total = sorted(orders, key=lambda order: order[1], reverse=True)
print(by_total)
print(sorted(orders, key=lambda order: (-order[1], order[0])))
print(max(orders, key=lambda order: order[1]))
```

```text
[('Bob', 50), ('Dan', 50), ('Ann', 30), ('Cid', 30)]
[('Bob', 50), ('Dan', 50), ('Ann', 30), ('Cid', 30)]
('Bob', 50)
```

- Sorting is **stable**: elements with equal keys keep their original order. That is why Bob comes before Dan, and Ann before Cid.
- A tuple as the key sorts by several fields. A minus before a number reverses the order of that field only.
- `min` and `max` accept the same `key`.

## The collections module

Four structures that replace handwritten code:

| Type | Task | Instead of |
|---|---|---|
| `defaultdict` | grouping | `if key not in d: d[key] = []` |
| `Counter` | counting | a loop with `get(key, 0) + 1` |
| `deque` | a queue, the last N elements | `list.pop(0)` |
| `namedtuple` | a record with named fields | a tuple with indexes |

```python
from collections import Counter, defaultdict, deque, namedtuple

sales = [("mouse", "north"), ("cable", "south"), ("mouse", "south"), ("mouse", "north")]

by_region = defaultdict(list)
for product, region in sales:
    by_region[region].append(product)
print(dict(by_region))

counts = Counter(product for product, _ in sales)
print(counts, counts["desk"], counts.most_common(1))

recent = deque(maxlen=2)
for product, _ in sales:
    recent.append(product)
print(recent)

Price = namedtuple("Price", ["amount", "currency"])
price = Price(12.5, "EUR")
print(price.amount, price[1], price._replace(amount=10))
```

```text
{'north': ['mouse', 'mouse'], 'south': ['cable', 'mouse']}
Counter({'mouse': 3, 'cable': 1}) 0 [('mouse', 3)]
deque(['mouse', 'mouse'], maxlen=2)
12.5 EUR Price(amount=10, currency='EUR')
```

- `defaultdict(list)` creates an empty list by itself on the first access to a key. Reading creates the key too: use `in` or `get` for a check.
- `Counter` returns `0` for a missing key and does not create it.
- `deque` adds and removes at both ends in O(1); `list.pop(0)` shifts all the elements. With `maxlen` old elements are pushed out.
- `namedtuple` is still a tuple. For new typed classes `dataclass` is usually more convenient ([module 05](../05-oop/basics.en.md)).

## Dictionaries: merging, iterating, views

```python
defaults = {"currency": "EUR", "limit": 20}
user = {"limit": 50}
print(defaults | user, {**defaults, **user})

stock = {"mouse": 9, "cable": 0, "desk": 0}
try:
    for name in stock:
        if stock[name] == 0:
            del stock[name]
except RuntimeError as error:
    print("RuntimeError:", error)

stock = {"mouse": 9, "cable": 0, "desk": 0}
print({name: qty for name, qty in stock.items() if qty})

names = stock.keys()            # a view, not a copy
stock["lamp"] = 3
print(names, names & {"lamp", "hub"})
```

```text
{'currency': 'EUR', 'limit': 50} {'currency': 'EUR', 'limit': 50}
RuntimeError: dictionary changed size during iteration
{'mouse': 9}
dict_keys(['mouse', 'cable', 'desk', 'lamp']) {'lamp'}
```

- In a merge the right operand wins.
- Keys cannot be removed or added during iteration. Build a new dictionary or iterate over a copy: `for name in list(stock)`.
- `keys()`, `values()` and `items()` return **views**: they see later changes of the dictionary. `keys()` supports set operations.

## Sets in practice

```python
cart = {"mouse", "cable", "gift-card"}
in_stock = {"mouse", "cable", "desk"}
print(sorted(cart - in_stock), cart <= in_stock, sorted(cart ^ in_stock))

seen = set()
unique = [x for x in ["b", "a", "b", "c", "a"] if not (x in seen or seen.add(x))]
print(unique, list(dict.fromkeys(["b", "a", "b", "c", "a"])))
```

```text
['gift-card'] False ['desk', 'gift-card']
['b', 'a', 'c'] ['b', 'a', 'c']
```

`<=` checks that everything in the cart is in stock. `dict.fromkeys` removes duplicates and keeps the order: a dictionary remembers insertion order, a set does not.

## What operations cost

| Operation | `list` | `deque` | `dict`, `set` |
|---|---|---|---|
| access by index or key | O(1) | O(n) in the middle | O(1) on average |
| append at the end | O(1) amortized | O(1) | O(1) on average |
| add or remove at the start | O(n) | O(1) | — |
| `x in container` | O(n) | O(n) | O(1) on average |
| `len()` | O(1) | O(1) | O(1) |
| sorting | O(n log n) | — | through `sorted` |

```python
import timeit

ids = list(range(100_000))
id_set = set(ids)
slow = timeit.timeit(lambda: 99_999 in ids, number=100)
fast = timeit.timeit(lambda: 99_999 in id_set, number=100)
print("set is at least 1000 times faster:", slow > fast * 1000)
```

```text
set is at least 1000 times faster: True
```

If an `in` check sits inside a loop over a large set of data, turn the list into a set once before the loop. The O(n) notation is explained in the [complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md) module.

## Money and fractions

```python
from decimal import ROUND_HALF_UP, Decimal

price = Decimal("19.99")
total = price * 3 * (1 - Decimal("0.15"))
print(total, total.quantize(Decimal("0.01"), rounding=ROUND_HALF_UP))
print(Decimal(0.1))
print(0.1 * 3, Decimal("0.1") * 3)
```

```text
50.9745 50.97
0.1000000000000000055511151231257827021181583404541015625
0.30000000000000004 0.3
```

- Create a `Decimal` from a string. `Decimal(0.1)` carries the whole error of the binary representation into an exact number.
- `quantize` rounds to the required number of digits by an explicit rule. The default is `ROUND_HALF_EVEN`, "banker's" rounding.
- `float` is off already at `0.1 * 3`. Money is kept in `Decimal` or in whole cents.

For measurements and calculations where exact equality is not needed, compare with a tolerance:

```python
import math

print(0.1 + 0.2 == 0.3, math.isclose(0.1 + 0.2, 0.3))
print(math.isclose(1e-12, 0.0), math.isclose(1e-12, 0.0, abs_tol=1e-9))
```

```text
False True
False True
```

A relative tolerance is useless next to zero: `abs_tol` is needed there.

## Text and bytes

`str` is Unicode characters, `bytes` is what lies in a file or goes over the network. An encoding always stands between them:

```python
text = "Café №5"
data = text.encode("utf-8")
print(len(text), len(data), data)
print(data.decode("utf-8") == text)
try:
    data.decode("ascii")
except UnicodeDecodeError as error:
    print(type(error).__name__, error.start)
print(data.decode("ascii", errors="replace"))
```

```text
7 10 b'Caf\xc3\xa9 \xe2\x84\x965'
True
UnicodeDecodeError 3
Caf�� ���5
```

The number of characters and the number of bytes differ: in UTF-8 `é` takes two bytes and `№` takes three. `UnicodeDecodeError` means that the bytes are read with the wrong encoding. `errors="replace"` suits logs but not data: the original text is lost.

## Formatting

```python
name, qty, price = "Mouse", 3, 1234.5
print(f"|{name:<8}|{name:>8}|{name:^8}|{name:*^9}|")
print(f"{price:,.2f} {price:.1e} {0.256:.1%} {qty:03d} {255:#x} {5:b}")
print(f"{qty=} {name!r}")
width = 10
print(f"{price:{width}.1f}")
```

```text
|Mouse   |   Mouse| Mouse  |**Mouse**|
1,234.50 1.2e+03 25.6% 003 0xff 101
qty=3 'Mouse'
    1234.5
```

After the colon: the fill and alignment (`<`, `>`, `^`), the width, the thousands separator, the precision, the type. `{qty=}` prints both the expression and the value, which helps in debugging. The width can be substituted with nested braces.

## Changing a copy without touching the original

```python
import copy

order = {"id": 1, "items": ["mouse"]}
shallow = {**order, "id": 2}
shallow["items"].append("cable")
print(order)

fixed = {**order, "id": 3, "items": [*order["items"], "desk"]}
print(order["items"], fixed["items"])
print(copy.deepcopy(order)["items"] is order["items"])
```

```text
{'id': 1, 'items': ['mouse', 'cable']}
['mouse', 'cable'] ['mouse', 'cable', 'desk']
False
```

`{**order, "id": 2}` is a shallow copy: the list of items stayed shared, and the addition shows up in the original order. In the second case the mutable field is built anew. `deepcopy` is reliable but slower: it walks the whole graph of objects.

## Common mistakes

- ❌ `[[0] * 3] * 2` for a table → ✅ `[[0] * 3 for _ in range(2)]`: in the first case both rows are the same list.
- ❌ `list.pop(0)` in a queue-processing loop → ✅ `deque.popleft()`.
- ❌ Removing list elements while iterating → ✅ build a new list: otherwise the iteration skips the neighbours of the removed ones.
- ❌ Gluing a long text with `+=` in a loop → ✅ collect a list and call `"".join(parts)`.
- ❌ `Decimal(19.99)` → ✅ `Decimal("19.99")`.
- ❌ Checking for emptiness with `len(items) == 0` → ✅ `if not items`; but `0` and `None` are false too, so a missing value is checked with `is None`.

## Related materials

- Deeper: [expert theory](expert.en.md) — a method reference, how lists and dictionaries work.
- Records with named fields: [classes and dataclass](../05-oop/overview.en.md).
- List and dictionary comprehensions: [module 08](../08-comprehensions-and-functional/overview.en.md).
- A priority queue on top of a list: [heaps](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md).
- The JavaScript counterpart: [types and values](../../../javascript/modules/02-types-and-values/overview.en.md).

## Sources

- [collections — Container datatypes](https://docs.python.org/3/library/collections.html)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [decimal](https://docs.python.org/3/library/decimal.html)
- [Unicode HOWTO](https://docs.python.org/3/howto/unicode.html)
- [Format Specification Mini-Language](https://docs.python.org/3/library/string.html#format-specification-mini-language)
- [TimeComplexity — Python Wiki](https://wiki.python.org/moin/TimeComplexity)
