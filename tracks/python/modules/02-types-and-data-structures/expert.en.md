---
title: "Types and data structures: expert"
lang: en
track: python
kind: module
doc: expert
slug: 02-types-and-data-structures
part: 1
tags: [data-model, object-identity, mutability, hashing, references, garbage-collection]
versions: "Python 3.15 (most of it 3.12+)"
status: verified
updated: 2027-01-02
---

# Types and data structures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

This builds on [advanced theory](advanced.en.md). It is a reference for the methods of built-in types, with the internals of lists, dictionaries and strings in CPython, traps and interview questions.

## Type reference

| Type | Mutable | Hashable | Literal | Empty value |
|---|---|---|---|---|
| `int`, `float`, `complex`, `bool` | no | yes | `42`, `1.5`, `2j`, `True` | `0`, `0.0`, `0j`, `False` |
| `str` | no | yes | `"text"`, `f"{x}"`, `r"\d"`, `t"{x}"` (3.14) | `""` |
| `bytes` | no | yes | `b"abc"` | `b""` |
| `bytearray` | yes | no | — | `bytearray()` |
| `tuple` | no | if its elements are | `(1, 2)`, `(1,)` | `()` |
| `list` | yes | no | `[1, 2]` | `[]` |
| `dict` | yes | no | `{"a": 1}` | `{}` |
| `frozendict` (3.15) | no | if its values are | — | `frozendict()` |
| `set` | yes | no | `{1, 2}` | `set()` |
| `frozenset` | no | yes | — | `frozenset()` |
| `range` | no | yes | — | `range(0)` |
| `NoneType` | no | yes | `None` | — |

Everything in the last column, and `None`, is false in a boolean context. Your own objects are true until they define `__bool__` or `__len__`.

### List methods

| Method | Effect | Complexity |
|---|---|---|
| `append(x)` | to the end | O(1) amortized |
| `extend(it)`, `+=` | append all elements | O(k) |
| `insert(i, x)` | insert before `i` | O(n) |
| `pop()` / `pop(i)` | remove and return | O(1) / O(n) |
| `remove(x)` | remove the first occurrence, `ValueError` if absent | O(n) |
| `index(x[, start, stop])`, `count(x)` | find, count | O(n) |
| `sort(key=None, reverse=False)` | sort in place, returns `None` | O(n log n) |
| `reverse()`, `copy()`, `clear()` | reverse, shallow copy, empty | O(n) |

Of these a tuple has only `index` and `count`.

### Dictionary methods

| Method | Effect |
|---|---|
| `d[k]`, `d.get(k, default=None)` | the value; `KeyError` or the default |
| `d.setdefault(k, v)` | the value; if absent, `v` is stored first |
| `d.pop(k[, default])` | remove and return |
| `d.popitem()` | remove and return the last inserted pair |
| `d.update(other)`, `d \|= other` | extend in place |
| `d \| other` | a new dictionary |
| `dict.fromkeys(it, value=None)` | keys from `it` with one shared value |
| `d.keys()`, `d.values()`, `d.items()` | live views |
| `reversed(d)` | keys in reverse insertion order |

Dictionary equality ignores the order. If the order matters too, there is `OrderedDict` with its `move_to_end` method.

### Set operations

| Operator | Method | In place |
|---|---|---|
| `a \| b` | `union` | `\|=`, `update` |
| `a & b` | `intersection` | `&=`, `intersection_update` |
| `a - b` | `difference` | `-=`, `difference_update` |
| `a ^ b` | `symmetric_difference` | `^=`, `symmetric_difference_update` |
| `a <= b`, `a < b` | `issubset`, a proper subset | — |
| — | `isdisjoint` | — |

Operators need sets on both sides, methods accept any iterable. `remove` of a missing element raises `KeyError`, `discard` stays silent.

### String methods

| Group | Methods |
|---|---|
| searching | `find`, `rfind` (−1 if absent), `index`, `rindex` (`ValueError`), `count`, `startswith`, `endswith` (accept a tuple) |
| splitting | `split`, `rsplit`, `splitlines`, `partition`, `rpartition`, `join` |
| edges | `strip`, `lstrip`, `rstrip`, `removeprefix`, `removesuffix` |
| case | `lower`, `upper`, `title`, `capitalize`, `swapcase`, `casefold` |
| replacing | `replace(old, new, count=-1)`, `translate` with `str.maketrans` |
| alignment | `ljust`, `rjust`, `center`, `zfill`, `expandtabs` |
| checks | `isalpha`, `isdigit`, `isdecimal`, `isnumeric`, `isalnum`, `isspace`, `isidentifier`, `isascii`, `isprintable`, `islower`, `isupper`, `istitle` |
| other | `format`, `format_map`, `encode` |

### Numbers

| Operation | Result |
|---|---|
| `n.bit_length()`, `n.bit_count()` | length in bits, number of ones |
| `n.to_bytes(length, byteorder)`, `int.from_bytes(b, byteorder)` | binary representation |
| `int("ff", 16)`, `int("0b101", 0)` | parsing in a base; `0` means by prefix |
| `x.is_integer()`, `x.as_integer_ratio()` | whether it is whole, the exact fraction |
| `x.hex()`, `float.fromhex(s)` | an exact lossless notation |
| `pow(a, b, mod)` | modular power |
| `divmod(a, b)` | `(a // b, a % b)` |

`float` is an IEEE 754 double: about 15–17 significant decimal digits. For exact fractions there is `fractions.Fraction`, for money `decimal.Decimal`.

## New in Python 3.15

```python
defaults = frozendict(currency="EUR", limit=20)
print(defaults | {"limit": 50}, isinstance(defaults, dict))
print({defaults: "cached"}[frozendict(limit=20, currency="EUR")])
try:
    defaults["limit"] = 1
except TypeError as error:
    print("TypeError:", error)

MISSING = sentinel("MISSING")


def set_discount(value=MISSING):
    return "unchanged" if value is MISSING else f"set to {value}"


print(MISSING, set_discount(), set_discount(None))
```

```text
frozendict({'currency': 'EUR', 'limit': 50}) False
cached
TypeError: 'frozendict' object does not support item assignment
MISSING unchanged set to None
```

- `frozendict` is an immutable dictionary. It can be a key or a default value. It is not a subclass of `dict`, so the general check is `isinstance(x, collections.abc.Mapping)`.
- `sentinel` creates a unique marker object for the case when `None` is a valid value. Before 3.15 people wrote `MISSING = object()`, which reads worse in messages and does not work in annotations.

## Internals

### The list

A list stores an array of references with spare room. When the room runs out, a new array about 1/8 larger is allocated and the references are copied:

```python
import sys

items, last = [], 0
for n in range(18):
    size = sys.getsizeof(items)
    if size != last:
        print(f"{n:>2} elements: {size} bytes")
        last = size
    items.append(n)
```

```text
 0 elements: 56 bytes
 1 elements: 88 bytes
 5 elements: 120 bytes
 9 elements: 184 bytes
17 elements: 248 bytes
```

Copying happens less and less often, so `append` costs O(1) on average. `getsizeof` counts only the array of references, not the elements themselves.

### The dictionary and the set

A dictionary is a hash table in two parts: a sparse array of indexes and a dense array of "hash, key, value" entries in insertion order. Hence the guaranteed order (since 3.7).

```mermaid
flowchart LR
    K["key"] --> H["hash(key)"] --> S["slot = hash and mask"]
    S --> I["index array"]
    I -->|empty| N["KeyError"]
    I -->|entry number| E["entry array"]
    E -->|"same object, or equal hash and =="| V["value"]
    E -->|another key| S2["next slot"] --> I
```

A key is looked up like this: compare identity, then the stored hash, then `==`. The table grows when it is two thirds full. A set works in a similar way but does not store insertion order.

The contract of a key: if `a == b`, then `hash(a) == hash(b)`, and the hash does not change while the object is in the table. An object whose hash changed gets lost:

```python
class Sku:
    def __init__(self, code):
        self.code = code

    def __hash__(self):
        return hash(self.code)

    def __eq__(self, other):
        return isinstance(other, Sku) and self.code == other.code


sku = Sku(1001)
stock = {sku: 9}
print(stock[Sku(1001)])         # equal key, another object
sku.code = 1002                  # the hash changed after insertion
print(sku in stock, Sku(1001) in stock, len(stock))
```

```text
9
False False 1
```

The entry is still there (`len` is 1), but the new hash leads to the wrong slot, and the old one finds an object that no longer equals the one sought. By default objects of your own classes are hashed by identity; a class that defines only `__eq__` gets `__hash__ = None` and cannot be a key.

Hashes of `str` and `bytes` depend on a random salt, different in every process: a protection against attacks that pick keys with the same hash. That is why the iteration order of a set of strings changes between runs, and why a hash must not be stored in a database. For experiments `PYTHONHASHSEED` fixes the salt; for stable fingerprints there is `hashlib`.

### The string

Characters of a string are stored in 1, 2 or 4 bytes each, by the widest of them (PEP 393). Indexing costs O(1) for any text, but a single emoji makes the whole string take four times the memory of ASCII. Short identifier-like strings from source code are kept in one copy (interning); `sys.intern` forces it.

### Bytes without copying

```python
data = bytearray(b"order:0042")
view = memoryview(data)
view[6:10] = b"0043"             # no copy: the bytearray itself changes
print(data, data[0], data[:1])
print((1042).to_bytes(4, "big"), int.from_bytes(b"\x00\x00\x04\x12", "big"))
```

```text
bytearray(b'order:0043') 111 bytearray(b'o')
b'\x00\x00\x04\x12' 1042
```

`memoryview` gives access to the memory of `bytes`, `bytearray` or an array without a copy: a slice of the view does not duplicate the data. One element of `bytes` is a number, a slice is `bytes` again.

Reference counting and the cycle collector are covered in [module 17](../17-data-model-internals/overview.en.md).

## Traps

### 1. `+=` with an element of a tuple

```python
record = (["mouse"], 2)
try:
    record[0] += ["cable"]
except TypeError as error:
    print("TypeError:", error)
print(record)
```

```text
TypeError: 'tuple' object does not support item assignment
(['mouse', 'cable'], 2)
```

The list changed, and the error was raised all the same. `record[0] += x` is two steps: `+=` extends the list in place, then the result is written into the tuple, and the second step fails.

### 2. Multiplying a nested list

```python
bad = [[0] * 3] * 2
bad[0][0] = 1
good = [[0] * 3 for _ in range(2)]
good[0][0] = 1
print(bad, good)
```

```text
[[1, 0, 0], [1, 0, 0]] [[1, 0, 0], [0, 0, 0]]
```

`* 2` repeats a reference to one and the same inner list.

### 3. Removing while iterating

```python
queue = [1, 2, 2, 3]
for x in queue:
    if x == 2:
        queue.remove(x)
print(queue)
```

```text
[1, 2, 3]
```

After a removal the elements shift left while the iteration index moves on: the second two was skipped.

### 4. Different literals, one key

```python
d = {1: "int", 1.0: "float", True: "bool"}
print(d)
print(hash(1) == hash(1.0) == hash(True), hash(-1) == hash(-2))
```

```text
{1: 'bool'}
True True
```

`1`, `1.0` and `True` are equal and have one hash, so they are one key. The first key and the last value remain. The hashes of `-1` and `-2` coincide by accident: −1 denotes an error in CPython.

### 5. `NaN`

```python
nan = float("nan")
print(nan == nan, nan in [nan], [nan] == [nan])
print(sorted([3, nan, 1]))
```

```text
False True True
[3, nan, 1]
```

`nan` is not equal to itself, but containers compare identity first, so `in` finds the same object. Sorting with `nan` is meaningless: comparisons with it are always false. Check with `math.isnan`.

### 6. `is` for numbers

```python
a, b = int("1000"), int("1000")
c, d = int("5000"), int("5000")
print(a is b, c is d, c == d)
```

```text
True False True
```

CPython creates small integers in advance: from −5 to 256 before 3.15, up to 1024 in 3.15. So `is` "works" on small numbers and breaks on large ones. The result depends on the version and on whether the compiler merged the literals into one constant. Compare numbers with `==`.

### 7. String methods that do something else

```python
print("www.w3.org".strip("w."), "www.w3.org".removeprefix("www."))
print("a  b".split(" "), "a  b".split(), "".split(","), "".split())
print("straße".upper(), "straße".casefold() == "STRASSE".casefold())
print("²".isdigit(), "²".isdecimal())
```

```text
3.org w3.org
['a', '', 'b'] ['a', 'b'] [''] []
STRASSE True
True False
```

- `strip("w.")` removes any characters of the set, not a substring: the `w` of `w3` vanished too.
- `split(" ")` and `split()` are different algorithms: without an argument repeated spaces collapse.
- `isdigit` is true for `²`, but `int("²")` fails: `isdecimal` is the right check before `int`.

### 8. Text that only looks the same

```python
import unicodedata

one, two = "é", "e\u0301"
print(one == two, len(one), len(two))
print(unicodedata.normalize("NFC", two) == one)
```

```text
False 1 2
True
```

A letter with a diacritic can be written as one character or as a letter with a mark. Normalize text before comparing and searching.

### 9. The limits of numbers

```python
print(round(2.675, 2), round(2.5), divmod(-7, 2), int(-3.5))
print(float("1e400"), 1e16 + 1, (0.1).as_integer_ratio())
try:
    int("9" * 5000)
except ValueError as error:
    print(str(error).split(";")[0])
```

```text
2.67 2 (-4, 1) -3
inf 1e+16 (3602879701896397, 36028797018963968)
Exceeds the limit (4300 digits) for integer string conversion: value has 5000 digits
```

- `round(2.675, 2)` gives `2.67`: in binary the number is slightly less than 2.675.
- `float` overflows to `inf` without an exception, and beyond 2⁵³ it loses units.
- Converting a string longer than 4300 digits to `int` is forbidden: the algorithm is slow, and without a limit it opened the way to attacks.

## Interview questions

<details>
<summary>1. How does <code>==</code> differ from <code>is</code>?</summary>

`==` calls `__eq__` and compares values, `is` checks that it is the same object. `is` is used for `None`, rarely for `True`/`False`, for enumerations and markers.

</details>

<details>
<summary>2. Why can a list not be a dictionary key?</summary>

It is mutable: after a change the hash would no longer match the slot, and the entry would be lost. That is why `__hash__` of `list` is `None`.

</details>

<details>
<summary>3. Is a tuple always hashable?</summary>

No. The hash of a tuple is built from the hashes of its elements; `hash(([1],))` raises `TypeError`.

</details>

<details>
<summary>4. What is the worst-case complexity of a dictionary lookup?</summary>

O(n): when all the keys fell into one probe chain. On average it is O(1). The random salt in string hashes keeps outsiders from picking such keys.

</details>

<details>
<summary>5. Why does a dictionary keep the order and a set does not?</summary>

Dictionary entries lie in a separate dense array in the order of insertion; since 3.7 this is part of the language. A set keeps its elements right in the sparse table, and the order is determined by hashes.

</details>

<details>
<summary>6. Why is <code>append</code> O(1) if the array has to be copied?</summary>

The array grows in proportion to its size, so n appends cause O(n) copies in total. A single call may cost O(n), the average one O(1).

</details>

<details>
<summary>7. What does <code>{1: "a", True: "b"}</code> print?</summary>

`{1: 'b'}`: the keys are equal, the first key and the last value remain.

</details>

<details>
<summary>8. How does <code>copy.copy</code> differ from <code>copy.deepcopy</code>, and what happens to reference cycles?</summary>

The first copies only the outer container, the second the whole graph. `deepcopy` remembers the objects it has already copied, so cycles and shared references are preserved and there is no infinite recursion.

</details>

<details>
<summary>9. How does <code>range(10**12)</code> differ from a list of the same numbers?</summary>

`range` stores three numbers and computes the elements. Indexing, `len` and the `in` check for integers take O(1).

</details>

<details>
<summary>10. How do you remove duplicates and keep the order?</summary>

`list(dict.fromkeys(items))`. A `set` loses the order, and if the elements are not hashable, what remains is an O(n²) list search or a key built from the element.

</details>

<details>
<summary>11. Why is <code>0.1 + 0.2 != 0.3</code>, and how do you live with it?</summary>

These fractions have no finite binary representation. For money use `Decimal` or integers; for measurements `math.isclose`.

</details>

<details>
<summary>12. How much memory does a list of a million numbers take?</summary>

About 8 MB for the references and roughly 28 bytes for every `int` object outside the cache, that is about 28 MB more. `array.array("q")` or a NumPy array stores the values themselves: 8 MB.

</details>

<details>
<summary>13. Why did a class with <code>__eq__</code> stop fitting into a set?</summary>

Defining `__eq__` without `__hash__` sets `__hash__` to `None`. Define a hash over the same fields and do not change them, or use `@dataclass(frozen=True)`.

</details>

## Trade-offs and alternatives

| Need | Standard choice | Alternative and reason |
|---|---|---|
| a record with fields | `dataclass` | `namedtuple` if a tuple is needed; `TypedDict` if the data stays a dictionary from JSON |
| millions of numbers | `list` | `array.array`, NumPy: less memory and fast operations |
| a queue | `deque` | `queue.Queue` between threads; `heapq` with priorities |
| a sorted collection with inserts | `bisect` + `list` | the `sortedcontainers` package for frequent inserts |
| immutable settings | `frozendict` (3.15) | `types.MappingProxyType`, a read-only view for older versions |

## Related materials

- [Advanced theory](advanced.en.md); the next module is [control flow and functions](../03-control-flow-and-functions/overview.en.md).
- Memory and object protocols: [module 17](../17-data-model-internals/expert.en.md).
- Hash tables as a data structure: [stacks, queues and hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md).
- Binary representation of numbers and text: [data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md).
- The JavaScript counterpart: [types and values](../../../javascript/modules/02-types-and-values/overview.en.md).

## Sources

- [Built-in Types](https://docs.python.org/3/library/stdtypes.html)
- [Data model](https://docs.python.org/3/reference/datamodel.html)
- [What's New In Python 3.15](https://docs.python.org/3/whatsnew/3.15.html)
- [PEP 814: Add frozendict built-in type](https://peps.python.org/pep-0814/)
- [PEP 661: Sentinel Values](https://peps.python.org/pep-0661/)
- [PEP 393: Flexible String Representation](https://peps.python.org/pep-0393/)
- [Floating-Point Arithmetic: Issues and Limitations](https://docs.python.org/3/tutorial/floatingpoint.html)
- [Integer string conversion length limitation](https://docs.python.org/3/library/stdtypes.html#integer-string-conversion-length-limitation)
- [CPython: dictobject.c](https://github.com/python/cpython/blob/main/Objects/dictobject.c)
