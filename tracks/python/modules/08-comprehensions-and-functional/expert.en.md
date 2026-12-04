---
title: "Comprehensions and functional style: expert"
lang: en
track: python
kind: module
doc: expert
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions and functional style: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Form | Example | Note |
|---|---|---|
| list | `[f(x) for x in it if p(x)]` | builds a `list` at once |
| dict | `{k(x): v(x) for x in it}` | with equal keys the last one wins |
| set | `{f(x) for x in it}` | duplicates are removed |
| generator | `(f(x) for x in it)` | lazy, one pass |
| several `for`s | `[… for a in A for b in B]` | left to right = outer → inner |
| several `if`s | `[… for x in it if p if q]` | the same as `p and q` |
| asynchronous | `[x async for x in aiter()]` | only inside `async def` |
| walrus | `[y for x in it if (y := f(x))]` | the variable `y` is visible outside the comprehension |

| `functools` | Purpose |
|---|---|
| `partial`, `partialmethod` | fix arguments |
| `reduce` | a fold |
| `cache`, `lru_cache`, `cached_property` | memoization |
| `wraps`, `update_wrapper` | wrapper metadata ([10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)) |
| `singledispatch`, `singledispatchmethod` | dispatch by type |
| `total_ordering` | complete the comparison operators |
| `cmp_to_key` | an old comparator → `key` |

## Internals

- **Inlined comprehensions (PEP 709, Python 3.12).** A comprehension used to be compiled into a nested function and called; now list, dict and set comprehensions are inlined into the function body, and the loop variable is isolated by saving and restoring it (`LOAD_FAST_AND_CLEAR`). Generator expressions are still separate functions:

```python
import dis

def f(xs):
    return [x * 2 for x in xs]

ops = [i.opname for i in dis.get_instructions(f)]
print("LOAD_FAST_AND_CLEAR" in ops, "MAKE_FUNCTION" in ops)
```

```text
True False
```

- Scoping is preserved: the comprehension variable is not visible outside.
- **`lambda`** compiles into an ordinary function object named `<lambda>`; the difference from `def` is only syntactic.

## Gotchas

### Scope

```python
x = "outer"
squares = [x for x in range(3)]
print(x)                          # the loop variable does not leak (Python 3)

for y in range(3):
    pass
print(y)                          # a for loop variable does leak
```

```text
outer
2
```

### Comprehensions in a class body

```python
class Config:
    factor = 10
    values = [1, 2, 3]
    try:
        scaled = [v * factor for v in values]
    except NameError as e:
        error = str(e)

print(Config.error)
```

```text
name 'factor' is not defined
```

The first iterable (`values`) is evaluated in the class scope, and the rest — in a nested scope that does not see class attributes. Move the computation into a method or use `Config.factor` after the class is created.

### lambda in a loop

```python
funcs = [lambda: i for i in range(3)]
print([f() for f in funcs])       # late binding: all see the last i

funcs = [lambda i=i: i for i in range(3)]
print([f() for f in funcs])       # a default argument captures the current value
```

```text
[2, 2, 2]
[0, 1, 2]
```

### Repeated keys

```python
pairs = [("a", 1), ("b", 2), ("a", 3)]
print({k: v for k, v in pairs})          # the last value wins

from collections import defaultdict
groups = defaultdict(list)
for k, v in pairs:
    groups[k].append(v)
print(dict(groups))
```

```text
{'a': 3, 'b': 2}
{'a': [1, 3], 'b': [2]}
```

### cache and mutable arguments

```python
from functools import cache

@cache
def total(items):
    return sum(items)

print(total((1, 2, 3)))
try:
    total([1, 2, 3])
except TypeError as e:
    print("TypeError:", e)
```

```text
6
TypeError: unhashable type: 'list'
```

The cache uses the arguments as a dict key, so they must be hashable. One more risk: `cache` on a method holds a reference to `self` and keeps the object from being freed.

### cached_property and changes

```python
from functools import cached_property

class Report:
    def __init__(self, rows: list[int]) -> None:
        self.rows = rows

    @cached_property
    def total(self) -> int:
        print("  computing")
        return sum(self.rows)

r = Report([1, 2, 3])
print(r.total, r.total)
r.rows.append(4)
print(r.total)                    # stale: the cache does not know about the change
del r.total
print(r.total)
```

```text
  computing
6 6
6
  computing
10
```

### Speed

```python
import timeit

setup = "data = list(range(10_000))"
loop = """
r = []
for x in data:
    r.append(x * 2)
"""
t_loop = min(timeit.repeat(loop, setup, number=300, repeat=5))
t_comp = min(timeit.repeat("[x * 2 for x in data]", setup, number=300, repeat=5))
t_map = min(timeit.repeat("list(map(lambda x: x * 2, data))", setup, number=300, repeat=5))
print("comprehension faster than loop:", t_comp < t_loop)
print("comprehension faster than map+lambda:", t_comp < t_map)
```

```text
comprehension faster than loop: True
comprehension faster than map+lambda: True
```

A comprehension is faster than a loop with `append`; `map` with a `lambda` loses to a comprehension because of a function call per element. `map` with a built-in function (`map(int, xs)`) can be faster than a comprehension. For large amounts of numbers — NumPy ([18 · Performance](../18-performance/overview.en.md)).

## Trade-offs and alternatives

- **A comprehension or a loop**: a comprehension is for purely building a collection; a loop is for side effects, `break`, complex logic.
- **A comprehension or `map`/`filter`**: a matter of taste and readability; PEP 8 and the community usually prefer comprehensions.
- **`lambda` or `def`**: `lambda` is an "in place" one-liner; anything reused or needing documentation is a `def`.
- **The functional style in Python** is limited: there is no tail-call optimization, `lambda` is a single expression. For data pipelines — generators and libraries like pandas/polars.

## Interview questions

<details><summary>1. Why is a list comprehension better than a loop with `append`?</summary>

It is shorter, expresses the intent "build a collection" and is usually faster: there is no lookup and call of the `append` method on every iteration.

→ [expert](expert.en.md#speed)

</details>

<details><summary>2. Where does a condition go in a comprehension — before or after `for`?</summary>

An `if` filter goes after `for`: `[x for x in xs if x > 0]`. A conditional expression for transformation goes before `for`: `[a if c else b for x in xs]`.

→ [basics](basics.en.md#list-comprehensions)

</details>

<details><summary>3. In which order do several `for`s in a comprehension run?</summary>

Left to right, like nested loops: `[x for row in m for x in row]` — the outer loop first.

→ [advanced](advanced.en.md#nested-comprehensions)

</details>

<details><summary>4. Does a comprehension variable leak out?</summary>

No (since Python 3): a comprehension has its own scope. The variable of a regular `for` remains after the loop.

→ [expert](expert.en.md#scope)

</details>

<details><summary>5. Why does `[lambda: i for i in range(3)]` return functions that all give 2?</summary>

Late binding: `lambda` reads `i` at call time, when the loop has already finished. The fix is a default argument `lambda i=i: i` or `functools.partial`.

→ [expert](expert.en.md#lambda-in-a-loop)

</details>

<details><summary>6. When to use `map`/`filter`, and when comprehensions?</summary>

With a ready-made function (`map(int, xs)`) `map` is short; with a `lambda` a comprehension reads better. Of these only `map`/`filter` and a generator expression are lazy.

→ [basics](basics.en.md#map-and-filter)

</details>

<details><summary>7. What does `functools.partial` do?</summary>

It creates a new callable with part of the arguments fixed: `partial(int, base=16)`.

→ [advanced](advanced.en.md#partial)

</details>

<details><summary>8. How does `cache` differ from `lru_cache`?</summary>

`cache` is an unbounded cache (the same as `lru_cache(maxsize=None)`); `lru_cache(maxsize=n)` evicts the least recently used entries. The arguments must be hashable.

→ [advanced](advanced.en.md#cache-and-lru_cache)

</details>

<details><summary>9. Why the walrus operator `:=` in comprehensions?</summary>

To compute a value once and use it both in the filter and in the result: `[m[1] for s in xs if (m := re.match(...))]`.

→ [advanced](advanced.en.md#the-walrus-operator)

</details>

<details><summary>10. Why does a comprehension in a class body not see class attributes?</summary>

The class scope is not visible in nested scopes; inside the comprehension only the first iterable (`values`) is available, `factor` is not.

→ [expert](expert.en.md#comprehensions-in-a-class-body)

</details>

<details><summary>11. What happens with repeated keys in a dict comprehension?</summary>

The last value wins; for grouping — `defaultdict(list)`.

→ [expert](expert.en.md#repeated-keys)

</details>

<details><summary>12. When is `cached_property` dangerous?</summary>

The value is computed once per object and is not updated when the data changes — it has to be reset with `del obj.attr`.

→ [expert](expert.en.md#cached_property-and-changes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: LINQ](../../../csharp/modules/07-linq/expert.en.md)
- [JavaScript: closures and functional style](../../../javascript/modules/10-closures-and-functional/overview.en.md)

## Sources

- [PEP 709: Inlined comprehensions](https://peps.python.org/pep-0709/)
- [Execution model: resolution of names (class scope)](https://docs.python.org/3/reference/executionmodel.html#resolution-of-names)
- [functools.cached_property](https://docs.python.org/3/library/functools.html#functools.cached_property)
- [Programming FAQ: lambdas defined in a loop](https://docs.python.org/3/faq/programming.html#why-do-lambdas-defined-in-a-loop-with-different-values-all-return-the-same-result)
