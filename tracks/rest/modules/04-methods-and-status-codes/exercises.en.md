---
title: "Exercises: 04 · Methods and status codes"
lang: en
track: rest
kind: module
doc: exercises
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · Methods and status codes

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. All exercises run on the server from [basics](basics.en.md).

## 1. 🟢 Replacement and edit

**Task:** change only the price of product 1 in two ways: `PUT` and `PATCH`.

<details><summary>Hint</summary>

For `PUT` read the product first.

</details>

<details><summary>Solution</summary>

```bash
curl http://127.0.0.1:8765/products/1
curl -X PUT http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' \
     -d '{"name": "Sencha", "price": 480, "note": "spring harvest"}'
curl -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"price": 480}'
```

`PUT` requires repeating all fields, otherwise they vanish.

</details>

## 2. 🟡 Validate values

**Task:** the price must be a positive integer, the name a non-empty string, and there must be no other fields except `note`. Otherwise `422`, for both `PUT` and `PATCH`.

<details><summary>Hint</summary>

Write one function that validates the resulting object.

</details>

<details><summary>Solution</summary>

```python
def valid(product):
    return (set(product) <= {"name", "price", "note"}
            and isinstance(product.get("name"), str) and product["name"] != ""
            and type(product.get("price")) is int and product["price"] > 0)

# in do_PUT, after the 400 check:
        if not valid(data):
            return self.send_json(422, {"error": "invalid product"})

# in do_PATCH, instead of the required fields check:
        if not valid(updated):
            return self.send_json(422, {"error": "invalid product"})
```

`type(...) is int` rejects `true`, which in Python is also an `int`.

</details>

## 3. 🔴 Recursive Merge Patch

**Task:** replace the merging in `do_PATCH` with the algorithm from [expert](expert.en.md) and check it on a nested object.

<details><summary>Hint</summary>

The function returns a new object and does not change the original.

</details>

<details><summary>Solution</summary>

```python
def merge_patch(target, patch):
    if not isinstance(patch, dict):
        return patch
    result = dict(target) if isinstance(target, dict) else {}
    for name, value in patch.items():
        if value is None:
            result.pop(name, None)
        else:
            result[name] = merge_patch(result.get(name), value)
    return result

# in do_PATCH:
        updated = merge_patch(products[key], data)
```

A copy at every level guarantees that a rejected patch does not change the storage.

</details>
