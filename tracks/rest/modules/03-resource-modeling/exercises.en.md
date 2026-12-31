---
title: "Exercises: 03 · Resources and URIs"
lang: en
track: rest
kind: module
doc: exercises
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 03 · Resources and URIs

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. Exercises 2 and 3 run on the server from [basics](basics.en.md).

## 1. 🟢 Compose addresses

**Task:** a customer leaves reviews of products. Compose addresses: reviews of a product, one review, adding a review.

<details><summary>Hint</summary>

A review makes no sense without a product but has its own identifier.

</details>

<details><summary>Solution</summary>

```text
GET  /products/{id}/reviews    list
POST /products/{id}/reviews    create
GET  /reviews/{reviewId}       one review
```

Creation goes into the product's collection because the ownership is known there; a ready review has a short address.

</details>

## 2. 🟡 404 for a non-existent customer

**Task:** add a set of customers `{5, 9, 11}` and return `404` if there is no such customer; `200` with an empty list if there are only no orders.

<details><summary>Hint</summary>

The condition is checked in the guard of `case`.

</details>

<details><summary>Solution</summary>

```python
customers = {5, 9, 11}

            case ["customers", customer, "orders"], _ if customer.isdigit() and int(customer) in customers:
                self.send_json(200, [o for o in orders.values() if o["customer"] == int(customer)])
```

`/customers/11/orders` gives `[]`, `/customers/404/orders` gives `404`.

</details>

## 3. 🔴 A redirect after renaming

**Task:** the product `black-assam` was renamed to `assam-gold`. The old address must answer `308` with `Location`.

<details><summary>Hint</summary>

A table "old slug — new one" and a check before looking up the product are needed.

</details>

<details><summary>Solution</summary>

```python
products["assam-gold"] = products.pop("black-assam")
renamed = {"black-assam": "assam-gold"}

            case ["products", slug], _ if slug in renamed:
                target = f"/products/{renamed[slug]}"
                self.send_json(308, {"location": target}, [("Location", target)])
```

`curl -L` will follow the new address.

</details>
