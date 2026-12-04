---
title: "Exercises: Comprehensions and functional style"
lang: en
track: python
kind: module
doc: exercises
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Comprehensions and functional style

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Word frequencies

**Task:** from a text build a dict "word → length" for words longer than 3 letters (lowercase, no punctuation) and a set of first letters.

**Expected result:** `{'python': 6, 'makes': 5, 'simple': 6, 'things': 6, 'easy': 4}` and `['e', 'm', 'p', 's', 't']`.

<details><summary>Hint</summary>

`w.strip('.,!').lower()`.

</details>

<details><summary>Solution</summary>

```python
text = "Python makes simple things easy, and it is fun!"
words = [w.strip(".,!?:").lower() for w in text.split()]
lengths = {w: len(w) for w in words if len(w) > 3}
print(lengths)
print(sorted({w[0] for w in lengths}))
```

```text
{'python': 6, 'makes': 5, 'simple': 6, 'things': 6, 'easy': 4}
['e', 'm', 'p', 's', 't']
```

</details>

## 2. 🟡 Top by a field

**Task:** from a list of order dicts get the names of the three customers with the largest total (sum per customer) using `defaultdict`, `sorted` and `itemgetter`.

**Expected result:** `['eve', 'ann', 'bob']`.

<details><summary>Hint</summary>

Group the sums first, then `sorted(totals.items(), key=itemgetter(1), reverse=True)[:3]`.

</details>

<details><summary>Solution</summary>

```python
from collections import defaultdict
from operator import itemgetter

orders = [
    {"customer": "ann", "total": 40}, {"customer": "bob", "total": 25},
    {"customer": "eve", "total": 90}, {"customer": "ann", "total": 30},
    {"customer": "max", "total": 10}, {"customer": "bob", "total": 5},
]
totals = defaultdict(int)
for o in orders:
    totals[o["customer"]] += o["total"]
top = sorted(totals.items(), key=itemgetter(1), reverse=True)[:3]
print([name for name, _ in top])
```

```text
['eve', 'ann', 'bob']
```

</details>

## 3. 🟡 Validators as data

**Task:** a dict "rule name → function" checks a password; the function `check(password)` returns the list of broken rules with a comprehension.

**Expected result:** `['digit', 'upper']` for `secretpass`, `[]` for `Secret123`.

<details><summary>Hint</summary>

`[name for name, ok in RULES.items() if not ok(password)]`.

</details>

<details><summary>Solution</summary>

```python
RULES = {
    "length": lambda p: len(p) >= 8,
    "digit": lambda p: any(c.isdigit() for c in p),
    "upper": lambda p: any(c.isupper() for c in p),
}


def check(password: str) -> list[str]:
    return [name for name, ok in RULES.items() if not ok(password)]


print(check("secretpass"), check("Secret123"))
```

```text
['digit', 'upper'] []
```

</details>

## 4. 🔴 Pipeline composition

**Task:** a function `pipeline(*steps)` returns a function that applies the steps left to right; build a cleanup of a list of strings: strip spaces, drop empty ones, lowercase, remove duplicates keeping the order.

**Expected result:** `['ann', 'bob', 'eve']`.

<details><summary>Hint</summary>

`functools.reduce(lambda acc, f: f(acc), steps, value)`; duplicates — `dict.fromkeys`.

</details>

<details><summary>Solution</summary>

```python
from functools import partial, reduce


def pipeline(*steps):
    return lambda value: reduce(lambda acc, f: f(acc), steps, value)


clean = pipeline(
    partial(map, str.strip),
    partial(filter, None),          # None keeps truthy items only
    partial(map, str.lower),
    lambda items: list(dict.fromkeys(items)),
)
print(clean([" Ann", "bob ", "", "ANN", "  ", "Eve"]))
```

```text
['ann', 'bob', 'eve']
```

</details>
