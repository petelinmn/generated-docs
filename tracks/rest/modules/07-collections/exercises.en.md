---
title: "Exercises: 07 · Collections"
lang: en
track: rest
kind: module
doc: exercises
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Collections

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. Exercises 2 and 3 change the server from the [basics](basics.en.md).

## 1. 🟢 Design a request

**Task:** black and green teas costing at most 9 dollars, cheapest first, names only, 10 per page. Prices are in cents. Write the address.

<details><summary>Hint</summary>

A filter, an upper bound, sorting, fields, size.

</details>

<details><summary>Solution</summary>

```text
GET /products?kind=black,green&max_price=900&sort=price&fields=name&limit=10
```

Other notations for the list and the bound are possible; what matters is having one for the whole API.

</details>

## 2. 🟡 An upper price bound

**Task:** add a `max_price` parameter.

<details><summary>Hint</summary>

Add the name to `ALLOWED` and filter before cutting the page.

</details>

<details><summary>Solution</summary>

```python
ALLOWED = {"limit", "offset", "cursor", "sort", "kind", "fields", "max_price"}
```

Before `if "cursor" in query:`:

```python
    cap = number(query, "max_price", 10**9)
    items = [p for p in items if p["price"] <= cap]
```

</details>

## 3. 🔴 The total count

**Task:** add `total` — the number of items matching the filters.

<details><summary>Hint</summary>

Count before applying the cursor and the offset.

</details>

<details><summary>Solution</summary>

```python
    total = len(items)  # after filters, before the cursor
```

```python
    body = {"items": page, "total": total}
```

Together with solution 2 the request `?max_price=900&sort=price` answers with `"total": 3` and two products on the page.

</details>
