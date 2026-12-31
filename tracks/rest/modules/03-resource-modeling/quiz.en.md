---
title: "Quiz: 03 · Resources and URIs"
lang: en
track: rest
kind: module
doc: quiz
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 03 · Resources and URIs

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What should the address of a product list be?

- A) `/getProducts`
- B) `/products`
- C) `/product_list.json`
- D) `/api?action=list`

<details><summary>Answer</summary>

**B.** The action is already given by the `GET` method. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where does a category filter belong?

- A) in the path
- B) in the query string
- C) in the `Allow` header
- D) in the fragment

<details><summary>Answer</summary>

**B.** The fragment is not sent to the server, `Allow` lists methods. → [Basics](basics.en.md)

</details>

## 3. 🟢 A cancellation has a reason and a refund amount. What to choose?

- A) `DELETE /orders/17`
- B) `POST /orders/17/cancellation`
- C) `GET /orders/17/cancel`
- D) `PUT /cancel`

<details><summary>Answer</summary>

**B.** A cancellation is a resource with data. `DELETE` would destroy the order, `GET` must not change state. → [Basics](basics.en.md)

</details>

## 4. 🟢 What will the learning server return?

```bash
curl http://127.0.0.1:8765/customers/9/orders
```

<details><summary>Answer</summary>

```text
[{"id": 18, "customer": 9, "status": "paid"}]
```

The collection contains only the orders of customer 9. → [Basics](basics.en.md)

</details>

## 5. 🟡 The address of a "favourite" relationship is known to the client. How to add it?

- A) `PUT`
- B) `GET`
- C) `OPTIONS`
- D) `HEAD`

<details><summary>Answer</summary>

**A.** Safe to repeat; the other methods do not change state by their meaning. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the true statements about identifiers

- [ ] A) a random UUID replaces a permission check
- [ ] B) sequential numbers reveal volumes
- [ ] C) a slug may change together with the name
- [ ] D) a client may compute the next identifier

<details><summary>Answer</summary>

**B, C.** Permissions are always checked, identifiers are opaque. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A product slug was renamed. What to answer at the old address?

- A) `404`
- B) `308` to the new address
- C) `200` with an empty body
- D) `500`

<details><summary>Answer</summary>

**B.** Addresses saved by clients keep working. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why must the /me response not be put into a shared cache?

<details><summary>Answer</summary>

The address is one, while the content depends on the user: someone else will get your data. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What will the server receive for this address?

```text
https://shop.example/products/1#reviews
```

- A) `/products/1#reviews`
- B) `/products/1`
- C) `/products`
- D) `reviews`

<details><summary>Answer</summary>

**B.** The fragment stays with the client. → [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug

```python
segments = unquote(path).split("/")
```

<details><summary>Answer</summary>

Decoding before splitting turns `%2F` into a separator. It should be `[unquote(p) for p in path.split("/")]`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: when is a verb in an address justified?

<details><summary>Key points of a good answer</summary>

- The operation has no data or state of its own.
- A contrived resource would confuse more.
- The method is `POST`, the exception is documented.

</details>
