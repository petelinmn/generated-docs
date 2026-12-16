---
title: "Exercises: TDD"
lang: en
track: testing
kind: module
doc: exercises
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
status: draft
updated: 2026-12-16
---

# Exercises: TDD

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Reverse conversion

Write `from_roman` with TDD: start with `"I"`.

<details><summary>Hint</summary>

A smaller digit before a bigger one is subtracted.

</details>

<details><summary>Solution</summary>

```python
VALUES = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}


def from_roman(text):
    total = 0
    for current, following in zip(text, text[1:] + " "):
        value = VALUES[current]
        total += -value if value < VALUES.get(following, 0) else value
    return total
```

</details>

## 2. FizzBuzz

Solve FizzBuzz in TDD cycles, writing the list of cases first.

<details><summary>Hint</summary>

1, 3, 5, 15.

</details>

<details><summary>Solution</summary>

```python
def fizzbuzz(n):
    return "Fizz" * (n % 3 == 0) + "Buzz" * (n % 5 == 0) or str(n)
```

</details>

## 3. A bug

What does `initials("")` return? Decide what the behaviour should be and fix it with a test.

<details><summary>Hint</summary>

An empty list of parts.

</details>

<details><summary>Solution</summary>

```python
def test_empty_name():
    assert initials("") == ""
```

</details>
