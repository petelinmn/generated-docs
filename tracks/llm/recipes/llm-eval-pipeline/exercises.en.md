---
title: "Exercises: A prompt evaluation pipeline"
lang: en
track: llm
kind: recipe
doc: exercises
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: A prompt evaluation pipeline

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A confusion matrix

**Task:** count (expected, got) pairs.

**Expected result:** `account->other: 1`.

<details><summary>Hint</summary>

`Counter`.

</details>

<details><summary>Solution</summary>

```python
from collections import Counter

pairs = [("billing", "billing"), ("account", "other"), ("bug", "bug")]
for (expected, got), n in Counter(pairs).items():
    if expected != got:
        print(f"{expected}->{got}: {n}")
```

```text
account->other: 1
```

</details>

## 2. Cost of a run

**Task:** 500 cases of 800 input and 100 output tokens at 3 and 15 per million (made-up).

**Expected result:** `1.95`.

<details><summary>Hint</summary>

multiply and add.

</details>

<details><summary>Solution</summary>

```python
print(500 * (800 * 3 + 100 * 15) / 1_000_000)
```

```text
1.95
```

</details>

## 3. A format check

**Task:** ensure the answer is JSON with a `label` key.

**Expected result:** `[True, False]`.

<details><summary>Hint</summary>

`try`.

</details>

<details><summary>Solution</summary>

```python
import json

def valid(text):
    try:
        return "label" in json.loads(text)
    except (json.JSONDecodeError, TypeError):
        return False

print([valid('{"label": "bug"}'), valid("bug")])
```

```text
[True, False]
```

</details>
