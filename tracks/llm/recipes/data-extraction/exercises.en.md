---
title: "Exercises: Extracting data from text"
lang: en
track: llm
kind: recipe
doc: exercises
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: Extracting data from text

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Exact money

**Task:** add `"0.10"` and `"0.20"` with `Decimal`.

**Expected result:** `0.30 True`.

<details><summary>Hint</summary>

build from strings.

</details>

<details><summary>Solution</summary>

```python
from decimal import Decimal

total = Decimal("0.10") + Decimal("0.20")
print(total, total == Decimal("0.30"))
```

```text
0.30 True
```

</details>

## 2. The first JSON object

**Task:** extract the first object when there are two.

**Expected result:** `{'a': 1}`.

<details><summary>Hint</summary>

`raw_decode`.

</details>

<details><summary>Solution</summary>

```python
import json

raw = 'x {"a": 1} and {"b": 2}'
print(json.JSONDecoder().raw_decode(raw[raw.index("{"):])[0])
```

```text
{'a': 1}
```

</details>

## 3. An unambiguous date

**Task:** reject a non-ISO date.

**Expected result:** `2026-04-03 rejected`.

<details><summary>Hint</summary>

`date.fromisoformat`.

</details>

<details><summary>Solution</summary>

```python
from datetime import date

def check(text):
    try:
        return str(date.fromisoformat(text))
    except ValueError:
        return "rejected"

print(check("2026-04-03"), check("03/04/2026"))
```

```text
2026-04-03 rejected
```

</details>
