---
title: "Exercises: Regular expressions"
lang: en
track: python
kind: module
doc: exercises
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Exercises: Regular expressions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Find dates

**Task:** extract all `YYYY-MM-DD` dates from a text.

**Expected result:** `['2026-12-29', '2027-01-05']`.

<details><summary>Hint</summary>

`\d{4}` and `\b`.

</details>

<details><summary>Solution</summary>

```python
import re

print(re.findall(r"\b\d{4}-\d{2}-\d{2}\b", "from 2026-12-29 to 2027-01-05"))
```

The pattern checks the shape, not that the date exists.

</details>

## 2. 🟡 Parsing an order line

**Task:** return a dictionary `{id: total}`.

**Expected result:** `{'A-1042': 7.5, 'B-7': 12.0}`.

<details><summary>Hint</summary>

Named groups and `finditer`.

</details>

<details><summary>Solution</summary>

```python
import re

PATTERN = re.compile(r"ORDER (?P<id>[A-Z]-\d+) total=(?P<total>\d+(?:\.\d+)?)")


def totals(line: str) -> dict[str, float]:
    return {m["id"]: float(m["total"]) for m in PATTERN.finditer(line)}


print(totals("ORDER A-1042 total=7.50 EUR; ORDER B-7 total=12 EUR"))
```

</details>

## 3. 🔴 Masking cards

**Task:** replace 16-digit numbers in a text with `**** 1234`.

**Expected result:** `card **** 4444`.

<details><summary>Hint</summary>

Groups of four digits with an optional space.

</details>

<details><summary>Solution</summary>

```python
import re

CARD = re.compile(r"\b(?:[0-9]{4}[ -]?){3}([0-9]{4})\b")
print(CARD.sub(r"**** \1", "card 1111 2222 3333 4444"))
```

For real data this is not enough: card formats differ.

</details>
