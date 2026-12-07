---
title: "Exercises: Structured data extraction"
lang: en
track: claude
kind: recipe
doc: exercises
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Exercises: Structured data extraction

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A quote check

**Task:** write a check that a quote occurs verbatim in a document.

**Expected result:** `True False`.

<details><summary>Hint</summary>

the `in` operator.

</details>

<details><summary>Solution</summary>

```python
def grounded(quote, document):
    return bool(quote) and quote in document

doc = "Total 80.00 EUR."
print(grounded("80.00 EUR", doc), grounded("90.00 EUR", doc))
```

```text
True False
```

</details>

## 2. Money without float

**Task:** convert line amounts to `Decimal` and compare with the total.

**Expected result:** `False True`.

<details><summary>Hint</summary>

`Decimal(str(x))`.

</details>

<details><summary>Solution</summary>

```python
from decimal import Decimal

lines, total = [0.1, 0.2], 0.3
print(sum(lines) == total, sum(Decimal(str(x)) for x in lines) == Decimal(str(total)))
```

```text
False True
```

</details>

## 3. A new rule

**Task:** add the rule "the invoice number starts with INV-".

**Expected result:** one problem for `7`.

<details><summary>Hint</summary>

`str.startswith`.

</details>

<details><summary>Solution</summary>

```python
def check_number(number):
    return [] if number.startswith("INV-") else [f"unexpected number {number!r}"]

print(check_number("INV-7"), check_number("7"))
```

```text
[] ["unexpected number '7'"]
```

</details>
