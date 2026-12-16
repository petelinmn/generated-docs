---
title: "Exercises: testing legacy code"
lang: en
track: testing
kind: module
doc: exercises
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
status: draft
updated: 2026-12-16
---

# Exercises: testing legacy code

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Thresholds

Add inputs around 1000 and explain the difference.

<details><summary>Hint</summary>

1000 and 1000.01.

</details>

<details><summary>Solution</summary>

```python
carts += [[("a", 1, 1000)], [("a", 1, 1000.01)]]
```

The discount of 50 applies only if the sum is strictly greater than 1000.

</details>

## 2. A seam

Make the date a parameter of `make_invoice` without breaking calls.

<details><summary>Hint</summary>

A `None` default.

</details>

<details><summary>Solution</summary>

```python
def make_invoice(c, items, today=None):
    today = today or datetime.date.today()
```

</details>

## 3. Refactoring

Replace the `c[1]` indexes with names and check with the golden test.

<details><summary>Hint</summary>

`NamedTuple`.

</details>

<details><summary>Solution</summary>

```python
class Customer(NamedTuple):
    name: str
    kind: str
```

A tuple stays a tuple, so old calls work; the golden test must stay green.

</details>
