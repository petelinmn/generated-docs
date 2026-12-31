---
title: "Exercises: 12 · Versioning and evolution"
lang: en
track: rest
kind: module
doc: exercises
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Versioning and evolution

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. The exercises use the code from the [basics](basics.en.md).

## 1. 🟢 Classification

**Task:** is it compatible: a new address `/v1/gifts`; `price` became a string; an order comment may now be at most 100 characters (was 500)?

<details><summary>Hint</summary>

Will an existing client keep working?

</details>

<details><summary>Solution</summary>

Yes; no; no — tighter validation rejects previous requests.

</details>

## 2. 🟡 An unknown value

**Task:** a function `label(status)` has to translate `in_stock` and `sold_out` and not crash on anything else.

<details><summary>Hint</summary>

A dictionary with a default.

</details>

<details><summary>Solution</summary>

```python
def label(status):
    return {"in_stock": "In stock", "sold_out": "Sold out"}.get(status, "Check availability")
```

The default must not allow a purchase: an unknown state is not "in stock".

</details>

## 3. 🔴 Expand without a version

**Task:** add a currency to `v1` so that existing clients keep working.

<details><summary>Hint</summary>

Do not change `price`.

</details>

<details><summary>Solution</summary>

```python
def v1(p):
    return {"id": p["id"], "name": p["name"], "price": p["cents"], "currency": "USD",
            "status": p["status"]}
```

`price` stays a number. But if a product may have another currency, an old client unaware of `currency` will show a wrong price: then such products are not given to it, or a new version is released.

</details>
