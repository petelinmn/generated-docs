---
title: "Exercises: flaky and deterministic tests"
lang: en
track: testing
kind: module
doc: exercises
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
status: draft
updated: 2026-12-16
---

# Exercises: flaky and deterministic tests

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A date

Make `is_weekend` testable without real time.

<details><summary>Hint</summary>

A date parameter.

</details>

<details><summary>Solution</summary>

```python
def is_weekend(today):
    return today.weekday() >= 5


def test_saturday():
    assert is_weekend(date(2026, 1, 3))
```

</details>

## 2. Waiting

Rewrite `time.sleep(2)` before a file check with `wait_until`.

<details><summary>Hint</summary>

The condition is that the file exists.

</details>

<details><summary>Solution</summary>

```python
wait_until(path.exists)
```

</details>

## 3. Order

A test compares `list(set_of_names) == ["a", "b"]`. Fix it.

<details><summary>Hint</summary>

Sorting.

</details>

<details><summary>Solution</summary>

```python
assert sorted(set_of_names) == ["a", "b"]
```

</details>
