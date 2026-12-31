---
title: "Exercises: 10 · Security"
lang: en
track: rest
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Security

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. Exercises 2 and 3 change the server from the [basics](basics.en.md).

## 1. 🟢 Status codes

**Task:** name the code: no token; a buyer's token on `DELETE /products/1`; someone else's order.

<details><summary>Hint</summary>

Is the client identified, and does the object need hiding?

</details>

<details><summary>Solution</summary>

`401`; `403` (the product is visible to all, nothing to hide); `404`.

</details>

## 2. 🟡 Close the invoices

**Task:** fix `/invoices/{id}`.

<details><summary>Hint</summary>

Do as with orders.

</details>

<details><summary>Solution</summary>

```python
            invoice = self.find(invoices, "/invoices/")
            if invoice is None or invoice["owner"] != user:
                return self.problem(404, "Not Found")
            return self.reply(200, invoice)
```

Alice gets `200` on `/invoices/1` and `404` on `/invoices/2`.

</details>

## 3. 🔴 One point of checking

**Task:** replace `find` with a function that takes the owner into account.

<details><summary>Hint</summary>

Pass the user as a parameter and return `None` for someone else's object.

</details>

<details><summary>Solution</summary>

```python
    def find_own(self, table, prefix, user):
        number = self.path.removeprefix(prefix)
        item = table.get(int(number)) if number.isdecimal() else None
        return item if item and item["owner"] == user else None
```

All access to `orders` and `invoices` goes through it, and the old `find` is deleted.

</details>
