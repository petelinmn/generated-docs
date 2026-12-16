---
title: "Exercises: mutation testing"
lang: en
track: testing
kind: module
doc: exercises
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
status: draft
updated: 2026-12-16
---

# Exercises: mutation testing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A new mutant

Add the mutation `// 10` → `* 10` and predict the result.

<details><summary>Hint</summary>

The test for 200.

</details>

<details><summary>Solution</summary>

The mutant is killed: `price(200)` returns -1800 instead of 180.

</details>

## 2. A boundary

Which tests kill the mutants of the condition `age >= 18`?

<details><summary>Hint</summary>

Two values.

</details>

<details><summary>Solution</summary>

```python
def test_adult_boundary():
    assert is_adult(18)
    assert not is_adult(17)
```

</details>

## 3. A threshold

Configure Stryker so that the build fails below 70%.

<details><summary>Hint</summary>

`--break-at`.

</details>

<details><summary>Solution</summary>

```bash
dotnet stryker --break-at 70
```

</details>
