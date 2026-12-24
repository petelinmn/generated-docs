---
title: "Iterators and generators: basics"
lang: en
track: python
kind: module
doc: basics
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Iterators and generators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md), [06 · Exceptions and context managers](../06-exceptions-and-context-managers/basics.en.md) · **Time:** ~2.5 h

## What this module is about

In [module 03](../03-control-flow-and-functions/basics.en.md) the `for` loop iterated lists and `range`. How does `for` know how to iterate a file, a dictionary or a query result? And what to do if the log holds a million orders and a list of them will not fit in memory or takes too long to build? The answer is the iteration protocol and generators: values are produced one by one, as needed.

By the end of the module the reader can:

- explain what `for` really does (`iter`, `next`, `StopIteration`);
- tell an iterable from an iterator;
- write generator functions and expressions and combine them into pipelines;
- choose between a list and a generator and use `itertools` for typical tasks.

## How iteration works

An analogy: a list is a box of ready letters that can be opened and counted. An iterator is a postman: he hands out letters one at a time, remembers where he stopped and reports when the letters run out. A generator is a postman who does not take letters from a box but writes each on request.

```mermaid
sequenceDiagram
    participant F as for loop
    participant I as iterator
    F->>I: iter(object)
    loop while there are values
        F->>I: next()
        I-->>F: value
    end
    F->>I: next()
    I-->>F: StopIteration
```

Definitions:

- **Iterable** — anything that can be looped over: it has an `__iter__` method returning an iterator.
- **Iterator** — an object with a `__next__` method that returns the next value or raises `StopIteration`.
- **Generator** — an iterator written as a function with `yield`: the function pauses at each `yield` and continues from the same place.
- **Lazy evaluation** — values are created only when requested.


## How for works

```python
nums = [10, 20, 30]
it = iter(nums)                 # what "for" does under the hood
print(next(it), next(it), next(it))
try:
    next(it)
except StopIteration:
    print("exhausted")

for ch in "hi":                 # strings, dicts, files, ranges are iterable too
    print(ch, end=" ")
print()
```

```text
10 20 30
exhausted
h i 
```

`for x in obj` means `it = iter(obj)`, then `next(it)` in a loop until `StopIteration` occurs. That is why `for` works with lists, strings, dicts, files, `range` and any of your own objects that support the protocol.

## An iterable and an iterator

```python
nums = [1, 2, 3]
it = iter(nums)
print(iter(nums) is iter(nums))   # a list makes a new iterator every time
print(iter(it) is it)             # an iterator returns itself
print(list(it), list(it))         # an iterator is used up once
print(list(nums), list(nums))     # a list can be iterated again
```

```text
False
True
[1, 2, 3] []
[1, 2, 3] [1, 2, 3]
```

| | Iterable | Iterator |
|---|---|---|
| Method | `__iter__` | `__iter__` (returns itself) and `__next__` |
| Examples | `list`, `str`, `dict`, `range`, a file* | the result of `iter()`, a generator, `zip`, `map`, `enumerate` |
| Repeated traversal | yes | no — it gets exhausted |

\* A file is itself an iterator over lines.

## Generator functions

A function with `yield` is a generator function: calling it returns a generator, and the body runs in steps.

```python
def countdown(n: int):
    print("  start")
    while n > 0:
        yield n                 # pause here and hand out a value
        n -= 1
    print("  end")


gen = countdown(3)
print(type(gen).__name__)       # nothing has run yet
print(next(gen))
print(list(gen))
```

```text
generator
  start
3
  end
[2, 1]
```

`start` is printed only on the first `next()`, `end` — when the generator is exhausted. Between `yield`s the function "sleeps", keeping its local variables.

## Generator expressions

```python
import sys

squares_list = [x * x for x in range(1_000_000)]
squares_gen = (x * x for x in range(1_000_000))
print(sys.getsizeof(squares_list) > 1_000_000, sys.getsizeof(squares_gen) < 1_000)
print(sum(x * x for x in range(1_000_000)))   # parentheses of the call are enough
```

```text
True True
333332833333500000
```

Round brackets instead of square ones give a lazy generator: it takes little memory however many elements it produces. If a generator expression is the only argument of a function, a second pair of brackets is not needed.

## Laziness

```python
def read_lines():
    for i in range(1, 1_000_000_000):          # "endless" source
        yield f"line {i}"


def first_matching(lines, word):
    for line in lines:
        if word in line:
            return line


print(first_matching(read_lines(), "7"))       # stops early: only 7 lines produced
```

```text
line 7
```

A generator does not compute values in advance: a source of a billion lines produced only seven — exactly as many as were needed.

## Files line by line

```python
from pathlib import Path

Path("log.txt").write_text("INFO start\nERROR disk\nINFO ok\nERROR net\n", encoding="utf-8")

with open("log.txt", encoding="utf-8") as f:   # a file is an iterator over lines
    errors = [line.strip() for line in f if line.startswith("ERROR")]
print(errors)
```

```text
['ERROR disk', 'ERROR net']
```

Iterating over a file reads it line by line without loading it whole — this is how logs of any size are processed.

## Built-in functions for iteration

```python
names = ["ann", "bob", "eve"]
ages = [31, 25, 40]

for i, name in enumerate(names, start=1):
    print(i, name)
print(list(zip(names, ages)))
print(dict(zip(names, ages)))
print(list(reversed(names)), sorted(ages, reverse=True))
print(any(a > 35 for a in ages), all(a > 18 for a in ages))
print(min(zip(ages, names)), max(names, key=len))
```

```text
1 ann
2 bob
3 eve
[('ann', 31), ('bob', 25), ('eve', 40)]
{'ann': 31, 'bob': 25, 'eve': 40}
['eve', 'bob', 'ann'] [40, 31, 25]
True True
(25, 'bob') ann
```

| Function | What it does |
|---|---|
| `enumerate(it, start=0)` | (number, element) pairs |
| `zip(a, b, …)` | tuples of corresponding elements |
| `reversed(seq)`, `sorted(it)` | reverse order, a new sorted list |
| `map(f, it)`, `filter(f, it)` | lazy transformation and filtering |
| `sum`, `min`, `max`, `any`, `all` | aggregates; `any`/`all` stop early |
| `iter`, `next(it, default)` | get an iterator, the next element with a default |

## A scenario: processing a log of a million orders

The task: from the order log select German orders and compute the sum. Each step is a separate generator; together they form a pipeline in which a record passes all stages one at a time.

```python
import sys


def orders(n):
    for i in range(1, n + 1):
        yield {"id": i, "total": (i % 7) * 10.0, "country": "DE" if i % 3 == 0 else "FR"}


def only_country(rows, code):
    for r in rows:
        if r["country"] == code:
            yield r


def totals(rows):
    for r in rows:
        yield r["total"]


pipeline = totals(only_country(orders(1_000_000), "DE"))
print(type(pipeline).__name__)
print(sum(pipeline))

big_list = [i for i in range(1_000_000)]
big_gen = (i for i in range(1_000_000))
print(sys.getsizeof(big_list) > 1_000_000, sys.getsizeof(big_gen) < 300)

first = next(totals(only_country(orders(10**12), "DE")))
print(first)
```

```text
generator
9999990.0
True True
30.0
```

### Walkthrough

- `pipeline` is a generator: after it is created not a single order exists yet. Work starts when `sum` asks for values; each record passes `orders → only_country → totals` and is at once forgotten. At any moment memory holds one record, not a million.
- A list of a million numbers is larger than a megabyte, while a generator object takes on the order of hundreds of bytes regardless of its "length".
- The last line shows the power of laziness: the source is declared for `10**12` orders, but `next` takes only the first matching value, so the program does not wait a trillion steps and returns `30.0` at once. With a list such a request would hang.
- Filters can be swapped and new stages added without touching the others: each generator knows only its input and output.

## Your own iterable and iterator

A class can be made iterable in two ways.

```python
class Countdown:
    def __init__(self, start):
        self.start = start

    def __iter__(self):
        n = self.start
        while n > 0:
            yield n
            n -= 1


class Cursor:
    def __init__(self, n):
        self.i, self.n = 0, n

    def __iter__(self):
        return self

    def __next__(self):
        if self.i >= self.n:
            raise StopIteration
        self.i += 1
        return self.i


c = Countdown(3)
print(list(c), list(c))
cur = Cursor(3)
print(list(cur), list(cur))
```

```text
[3, 2, 1] [3, 2, 1]
[1, 2, 3] []
```

### Walkthrough

- `Countdown` is an iterable: `__iter__` is a generator, so a new iterator is created at every `for`, and `c` can be iterated repeatedly.
- `Cursor` is an iterator: it keeps its position in the object itself and returns itself from `__iter__`. It is single-use: the second `list(cur)` is empty.
- The rule: collections are made iterable (repeatable iteration), single-use streams are made iterators. The simplest way is to write `__iter__` as a generator.

## When a generator's code runs

```python
def gen():
    print("start")
    yield 1
    print("middle")
    yield 2
    print("end")


g = gen()
print("created")
print(next(g))
print(next(g))
try:
    next(g)
except StopIteration:
    print("stop")
```

```text
created
start
1
middle
2
end
stop
```

Calling `gen()` does not execute the code — it only creates a generator (`created` is printed before `start`). Each `next` runs the body up to the next `yield`; when the function ends, `StopIteration` occurs, which `for` handles itself.

## Delegation: `yield from`

When one generator must hand out the values of another, `yield from` is written instead of a nested loop:

```python
def flatten(groups):
    for g in groups:
        yield from g


print(list(flatten([[1, 2], (3,), range(4, 6)])))
```

```text
[1, 2, 3, 4, 5]
```

`yield from g` passes out all values of the iterable `g`, one by one. It is shorter than the loop `for x in g: yield x` and correctly passes exceptions and closing into the nested generator. A typical use is walking nested structures: directories, trees, groups of orders.

## Traps of laziness

Laziness saves memory but moves code execution to the moment of consumption. Three non-obvious consequences follow.

**Errors occur not where the generator is created.**

```python
def parse(lines):
    for line in lines:
        yield int(line)


nums = parse(["1", "x", "3"])
print("created, no error yet")
try:
    print(list(nums))
except ValueError as e:
    print("ValueError raised during iteration:", e)
```

```text
created, no error yet
ValueError raised during iteration: invalid literal for int() with base 10: 'x'
```

Creating `parse(...)` checks nothing: an incorrect line is discovered only when iteration reaches it. Error handling is placed around the place of consumption, not around the call of the generator function.

**Resources are closed when the generator ends or is closed.**

```python
def read_numbers(path):
    with open(path) as f:
        for line in f:
            yield int(line)


it = read_numbers("n.txt")
print(next(it))
it.close()
print("closed early; file released")
```

```text
1
closed early; file released
```

The file stays open while the generator is paused. If iteration is interrupted early, calling `close()` (or leaving `for` and garbage collection) triggers the `finally`/exit from `with` inside the generator. For long-lived resources it is better to control this moment explicitly.

**An expression in a generator is evaluated late.**

```python
xs = [1, 2, 3]
gen = (x for x in xs)
xs.append(4)
print(list(gen))

limit = 2
gen2 = (x for x in range(5) if x < limit)
limit = 4
print(list(gen2))
```

```text
[1, 2, 3, 4]
[0, 1, 2, 3]
```

The iterated collection `xs` is taken at creation, but it is the same object, so an element added later is visible. The variable `limit` is read at every step, so the generator sees the new value `4`. The rule: do not change data while lazy iteration goes over it, and do not count on a "snapshot" of values.

## Useful `itertools` tools

```python
import itertools

print(list(itertools.islice(orders(10), 3, 5)))
print(list(itertools.batched(range(7), 3)))
```

```text
[{'id': 4, 'total': 40.0, 'country': 'FR'}, {'id': 5, 'total': 50.0, 'country': 'FR'}]
[(0, 1, 2), (3, 4, 5), (6,)]
```

`islice` cuts a slice from any iterator (a generator has no indices), `batched` (Python 3.12+) splits a stream into batches — handy for sending data in portions.

## When to use what

| Situation | Choice | Why |
|---|---|---|
| data is small, repeated access, `len`, indices are needed | a list | simplicity |
| a large or infinite stream, one pass | a generator | memory savings, laziness |
| a chain of data transformations | a generator pipeline | each step is simple, memory is constant |
| your own collection | `__iter__` as a generator | repeated iteration for free |
| only the first matching value is needed | `next(generator, default)` | stops at once |
| the result is needed several times | a list or `itertools.tee` | a generator is single-use |

Comparison with other languages: Python generators correspond to `yield return` and `IEnumerable<T>` in C# and to `function*` generators in JavaScript. LINQ in C# builds the same lazy pipelines.

## Try it yourself

1. What does `g = (x * 2 for x in range(3)); print(list(g), list(g))` print and why?
2. How to get the first five German orders from `orders(10**12)`?
3. In `Cursor.__iter__` replace the return with `return Cursor(self.n)`. What changes with two `list(cur)` calls?
4. What happens if `print(len(pipeline))` is called before `sum` in `pipeline`?

<details>
<summary>Answers</summary>

1. `[0, 2, 4] []`: a generator is single-use, the second `list` gets an already empty iterator.
2. `list(itertools.islice(only_country(orders(10**12), "DE"), 5))`: `islice` stops the iteration after the fifth element.
3. Each `list(cur)` gets a fresh iterator, so both return `[1, 2, 3]`: `Cursor` becomes repeatedly iterable.
4. `TypeError: object of type 'generator' has no len()`: a generator has no length until it is fully passed.

</details>

## Common mistakes

- Traversing an iterator or a generator a second time and getting nothing.
- Expecting a generator function to run when called.
- `list(...)` of a big generator "just in case" — all the memory savings are lost.
- Using `len()` or indexing on a generator.

## Summary

- `for` calls `iter()`, then `next()` until `StopIteration`; so it works with any iterable.
- An iterator is single-use; an iterable produces new iterators.
- A function with `yield` is a generator: code runs on request, state is preserved between values.
- A generator pipeline processes a stream with constant memory; `itertools` provides ready operations (`islice`, `batched`).
- A list suits repeated access, a generator suits large and single-pass data.

**Next:** generator expressions are a special case of a more general notation that builds lists, dictionaries and sets in one line. The [next module](../08-comprehensions-and-functional/basics.en.md) covers comprehensions and the functional style.

## Related materials

- [Advanced theory](advanced.en.md): custom iterators, pipelines, `itertools`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.en.md)

## Sources

- [Python Tutorial: Iterators](https://docs.python.org/3/tutorial/classes.html#iterators)
- [Python Tutorial: Generators](https://docs.python.org/3/tutorial/classes.html#generators)
- [Glossary: iterable, iterator, generator](https://docs.python.org/3/glossary.html#term-iterator)
- [Built-in Functions](https://docs.python.org/3/library/functions.html)
