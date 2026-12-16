---
title: "Exercises: property-based testing"
lang: en
track: testing
kind: module
doc: exercises
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
status: draft
updated: 2026-12-16
---

# Exercises: property-based testing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Reverse

Write properties for reversing a list.

<details><summary>Hint</summary>

Two reversals and the length.

</details>

<details><summary>Solution</summary>

```python
@given(st.lists(st.integers()))
def test_reverse(items):
    reversed_ = items[::-1]
    assert reversed_[::-1] == items
    assert len(reversed_) == len(items)
```

</details>

## 2. Fix

Fix `total` from the example and check that the property passes.

<details><summary>Hint</summary>

Remove the filter.

</details>

<details><summary>Solution</summary>

```python
def total(numbers):
    return sum(numbers)
```

</details>

## 3. Stack

Fix the bug in `Stack.pop`.

<details><summary>Hint</summary>

`pop()` without an argument.

</details>

<details><summary>Solution</summary>

```python
def pop(self):
    return self.items.pop() if self.items else None
```

</details>
