---
title: "Iterators and generators: expert"
lang: en
track: python
kind: module
doc: expert
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Iterators and generators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Protocol / ABC (`collections.abc`) | Methods |
|---|---|
| `Iterable` | `__iter__` |
| `Iterator` | `__iter__`, `__next__` |
| `Reversible` | `__reversed__` |
| `Generator` | `send`, `throw`, `close` + `Iterator` |
| `AsyncIterable` / `AsyncIterator` / `AsyncGenerator` | `__aiter__`, `__anext__`, `asend`, `athrow`, `aclose` |

```python
from collections.abc import Iterable, Iterator, Generator


def gen():
    yield 1


g = gen()
print(isinstance([1], Iterable), isinstance([1], Iterator))
print(isinstance(g, Iterator), isinstance(g, Generator))
print([m for m in ("send", "throw", "close", "gi_frame") if hasattr(g, m)])
```

```text
True False
True True
['send', 'throw', 'close', 'gi_frame']
```

| Generator method | Action |
|---|---|
| `next(g)` / `g.send(None)` | run until the next `yield` |
| `g.send(v)` | resume, `yield` returns `v` |
| `g.throw(exc)` | raise an exception at the pause point |
| `g.close()` | raise `GeneratorExit`; if the generator yields a value — `RuntimeError` |

| Function | Peculiarity |
|---|---|
| `iter(obj)` | `__iter__`, and if there is none — the old `__getitem__` protocol with indexes 0, 1, 2… |
| `iter(callable, sentinel)` | call until `sentinel` is returned |
| `next(it, default)` | return `default` instead of `StopIteration` |
| `zip(..., strict=True)` | `ValueError` on different lengths (3.10+) |
| `map(f, *its, strict=True)` | the same for `map` (3.14+) |

The old sequence protocol and the "sentinel" form:

```python
class Squares:
    def __getitem__(self, i: int) -> int:     # the old sequence protocol
        if i >= 4:
            raise IndexError(i)
        return i * i


print(list(Squares()), 9 in Squares())
```

```text
[0, 1, 4, 9] True
```

```python
import io

stream = io.StringIO("abcdefgh")
for chunk in iter(lambda: stream.read(3), ""):   # call until it returns the sentinel
    print(chunk)
```

```text
abc
def
gh
```

## Internals

- A **generator** keeps its frame: the local variables and the position in the bytecode. `next()` resumes the frame until the next `yield`, then the frame is suspended again.
- In the bytecode this shows as `RETURN_GENERATOR` at the start, `YIELD_VALUE` and `RESUME` after each pause point:

```python
import dis


def gen():
    x = yield 1
    yield x


dis.dis(gen)
```

```text
   4           RETURN_GENERATOR
               POP_TOP
       L1:     RESUME                   0

   5           LOAD_SMALL_INT           1
               YIELD_VALUE              0
               RESUME                   9
               STORE_FAST               0 (x)

   6           LOAD_FAST_BORROW         0 (x)
               YIELD_VALUE              0
               RESUME                   9
               POP_TOP
               LOAD_COMMON_CONSTANT     7 (None)
               RETURN_VALUE

  --   L2:     CALL_INTRINSIC_1         3 (INTRINSIC_STOPITERATION_ERROR)
               RERAISE                  1
ExceptionTable:
  L1 to L2 -> L2 [0] lasti
```

- The generator **states**:

```python
import inspect


def gen():
    yield 1


g = gen()
print(inspect.getgeneratorstate(g))
next(g)
print(inspect.getgeneratorstate(g))
for _ in g:
    pass
print(inspect.getgeneratorstate(g))
```

```text
GEN_CREATED
GEN_SUSPENDED
GEN_CLOSED
```

- `StopIteration.value` holds the value of the generator's `return` — this is how `yield from` gets the result.
- `async def` + `yield` gives an asynchronous generator; `async def` coroutines historically grew out of generators (PEP 342 → PEP 492).

## Gotchas

### Iterator exhaustion

```python
nums = (x for x in range(5))
print(3 in nums)        # consumes 0..3
print(list(nums))       # only what is left
print(sum(nums))        # already empty
```

```text
True
[4]
0
```

`in`, `sum`, `list`, `max` consume an iterator. If the data is needed twice, save it in a list or create the generator again.

### Late binding

```python
values = [1, 2, 3]
gen = (v * 10 for v in values)
values.append(4)                # the generator is evaluated later
print(list(gen))

factor = 10
gen2 = (v * factor for v in [1, 2])
factor = 100                    # free variables are looked up at iteration time
print(list(gen2))
```

```text
[10, 20, 30, 40]
[100, 200]
```

A generator expression evaluates the first `for` (the source) immediately, and the rest — during iteration. Changes to the list and to free variables before iteration are visible.

### StopIteration inside a generator

```python
def first(it):
    return next(it)             # StopIteration leaks into the generator below


def firsts(lists):
    for lst in lists:
        yield first(iter(lst))


try:
    print(list(firsts([[1], [], [3]])))
except RuntimeError as e:
    print("RuntimeError:", e)
```

```text
RuntimeError: generator raised StopIteration
```

`next()` on an empty iterator raised `StopIteration` inside a generator. Since PEP 479 it is turned into `RuntimeError`: otherwise the outer `list()` would silently stop. Use `next(it, default)`.

### groupby without sorting

```python
import itertools as it

words = ["apple", "bob", "avocado", "banana"]
print([(k, list(g)) for k, g in it.groupby(words, key=lambda w: w[0])])
words.sort(key=lambda w: w[0])
print([(k, list(g)) for k, g in it.groupby(words, key=lambda w: w[0])])
```

```text
[('a', ['apple']), ('b', ['bob']), ('a', ['avocado']), ('b', ['banana'])]
[('a', ['apple', 'avocado']), ('b', ['bob', 'banana'])]
```

### zip silently truncates

```python
print(list(zip([1, 2, 3], "ab")))         # silently truncated
try:
    list(zip([1, 2, 3], "ab", strict=True))
except ValueError as e:
    print("ValueError:", e)
```

```text
[(1, 'a'), (2, 'b')]
ValueError: zip() argument 2 is shorter than argument 1
```

### Changing a collection while iterating

```python
d = {"a": 1, "b": 2}
try:
    for k in d:
        d[k + k] = 0
except RuntimeError as e:
    print("RuntimeError:", e)

nums = [2, 4, 6, 7]
for n in nums:
    if n % 2 == 0:
        nums.remove(n)          # skips the element after the removed one
print(nums)
```

```text
RuntimeError: dictionary changed size during iteration
[4, 7]
```

A dict forbids changing its size during iteration; a list allows it, but elements get skipped. Iterate over a copy (`list(d)`, `nums[:]`) or build a new collection.

## Trade-offs and alternatives

- **A generator or a list**: a generator saves memory and time to the first result; a list gives repeated traversal, `len` and indexing, and for small data it is often faster.
- **A generator or an iterator class**: a generator is shorter; a class is needed when the iterator has extra state or methods (`reset`, `peek`).
- **`send()` coroutines** are rarely written by hand today: for concurrency there is `async`/`await` ([14 · Asyncio](../14-asyncio/overview.en.md)).
- **`itertools` or pandas/polars**: for tabular data and vector operations — analysis libraries ([21 · Data analysis](../21-data-analysis/overview.en.md)).

## Interview questions

<details><summary>1. How does an iterable differ from an iterator?</summary>

An iterable (`list`, `str`, `dict`) can hand out an iterator through `__iter__` and can be traversed many times. An iterator is an object with `__next__` that remembers its position; it is exhausted once, and `iter(it) is it`.

→ [basics](basics.en.md#an-iterable-and-an-iterator)

</details>

<details><summary>2. What happens when a generator function is called?</summary>

The body does not run: a generator object is returned. The code runs up to the first `yield` only on the first `next()`.

→ [basics](basics.en.md#generator-functions)

</details>

<details><summary>3. How does iteration end?</summary>

`__next__` raises `StopIteration`; `for` catches it and leaves the loop. In a generator — leaving the function or `return`.

→ [basics](basics.en.md#how-for-works)

</details>

<details><summary>4. Why is a generator expression better than a list?</summary>

Values are computed lazily, one at a time: O(1) memory instead of O(n), and you can stop early. The downside — it is traversed once, there is no `len` and no indexing.

→ [basics](basics.en.md#generator-expressions)

</details>

<details><summary>5. What does `yield from` do?</summary>

It delegates iteration to a nested iterator, passes `send`/`throw` through and returns the value of the nested generator's `return`.

→ [advanced](advanced.en.md#yield-from)

</details>

<details><summary>6. Why "prime" a generator before `send`?</summary>

The first `send` must arrive when the generator is paused at a `yield`; before that only `send(None)`/`next()` is allowed, otherwise `TypeError`.

→ [advanced](advanced.en.md#send-and-close)

</details>

<details><summary>7. What happens to a `StopIteration` raised inside a generator?</summary>

Since PEP 479 (Python 3.7) it is turned into `RuntimeError` so that it does not silently cut the outer iteration short.

→ [expert](expert.en.md#stopiteration-inside-a-generator)

</details>

<details><summary>8. Why did `itertools.groupby` produce repeated keys?</summary>

It groups only adjacent elements; the data must first be sorted by the same key.

→ [expert](expert.en.md#groupby-without-sorting)

</details>

<details><summary>9. When does `finally` in a generator run?</summary>

On exhaustion, on `close()` (`GeneratorExit` is raised at the `yield`) or when an unfinished generator is garbage collected.

→ [advanced](advanced.en.md#send-and-close)

</details>

<details><summary>10. Why is `zip` dangerous for data of different lengths?</summary>

It silently truncates to the shortest; `zip(..., strict=True)` (3.10+) raises `ValueError`.

→ [expert](expert.en.md#zip-silently-truncates)

</details>

<details><summary>11. What is the simplest way to make a class iterable?</summary>

Make `__iter__` a generator method with `yield`: each `for` gets a new iterator.

→ [advanced](advanced.en.md#the-iterator-protocol-in-your-class)

</details>

<details><summary>12. What does `list(gen)` print after `x in gen`?</summary>

Only the elements after the found one: `in` consumes the iterator up to the match.

→ [expert](expert.en.md#iterator-exhaustion)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: LINQ](../../../csharp/modules/07-linq/expert.en.md)
- [17 · Data model and internals](../17-data-model-internals/overview.en.md)

## Sources

- [collections.abc](https://docs.python.org/3/library/collections.abc.html)
- [Generator-iterator methods](https://docs.python.org/3/reference/expressions.html#generator-iterator-methods)
- [PEP 479: Change StopIteration handling inside generators](https://peps.python.org/pep-0479/)
- [iter()](https://docs.python.org/3/library/functions.html#iter)
- [inspect.getgeneratorstate](https://docs.python.org/3/library/inspect.html#inspect.getgeneratorstate)
- [itertools.groupby](https://docs.python.org/3/library/itertools.html#itertools.groupby)
