---
title: "Exercises: 05 · Representations"
lang: en
track: rest
kind: module
doc: exercises
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 05 · Representations

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. Exercises 2 and 3 run on the server from [basics](basics.en.md).

## 1. 🟢 Fix a representation

**Task:** fix the notation mistakes.

```text
{"id": 12345678901234567890, "price": 0.1, "created": "31/12/2026", "tags": null}
```

<details><summary>Hint</summary>

Four fields, four problems.

</details>

<details><summary>Solution</summary>

```text
{"id": "12345678901234567890", "price": {"amount": "0.10", "currency": "RUB"},
 "createdAt": "2026-12-31T00:00:00Z", "tags": []}
```

If only the day matters, the field is called `createdDate` and written as `"2026-12-31"`.

</details>

## 2. 🟡 Add a format

**Task:** add `text/plain` with the line `order 9007199254740993: 1290.00 RUB`.

<details><summary>Hint</summary>

A function and an entry in `OFFERS` are enough.

</details>

<details><summary>Solution</summary>

```python
def as_text():
    return f"order {order['id']}: {order['total']['amount']} {order['total']['currency']}\n"


OFFERS = {"application/json": lambda: json.dumps(order), "text/csv": as_csv, "text/plain": as_text}
```

The order in `OFFERS` breaks ties: `text/*` still gets CSV.

</details>

## 3. 🔴 Do not fail on a bad q

**Task:** `Accept: text/csv;q=abc` drops the connection. Treat an invalid weight as zero.

<details><summary>Hint</summary>

`float` raises `ValueError`.

</details>

<details><summary>Solution</summary>

```python
        for param in params:
            if param.startswith("q="):
                try:
                    q = float(param[2:])
                except ValueError:
                    q = 0.0
```

Headers come from the client, so they must be parsed like any external input.

</details>
