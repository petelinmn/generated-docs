---
title: "Quiz: 07 · Collections"
lang: en
track: rest
kind: module
doc: quiz
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Collections

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens with an insert at the front between offset pages?

- A) an item repeats
- B) an item disappears
- C) a `409` error
- D) nothing

<details><summary>Answer</summary>

**A.** Everything shifts one place forward. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does the cursor of the training server contain?

- A) a page number
- B) the key of the last item
- C) a copy of the page
- D) a user token

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 How does a client get the address of the next page?

<details><summary>Answer</summary>

It takes `next` from the body or `Link`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `?limit=1000` return on the training server?

- A) all products
- B) 100 products
- C) `400`
- D) `500`

<details><summary>Answer</summary>

**C.** → [Basics](basics.en.md)

</details>

## 5. 🟡 Which query corresponds to a cursor over `(price, id)`?

- A) `OFFSET 700`
- B) `WHERE (price, id) > (700, 1) ORDER BY price, id`
- C) `WHERE price > 700`
- D) `WHERE id > 1 ORDER BY price`

<details><summary>Answer</summary>

**B.** C loses other products at 700. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why request `LIMIT 21` for a page of 20?

<details><summary>Answer</summary>

To learn whether there is a next page without `COUNT`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select what is true about `total`

- [ ] A) it is always free
- [ ] B) it needs a separate count
- [ ] C) it may be approximate
- [ ] D) HTTP requires it

<details><summary>Answer</summary>

**B, C.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```python
query = f"SELECT * FROM products ORDER BY {request_args['sort']}"
```

<details><summary>Answer</summary>

Injection and unrestricted sorting. A dictionary of allowed values is needed. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 A cursor from `sort=price` is sent with `sort=-price`. What does the training server answer?

- A) `400`
- B) an empty list
- C) the first page
- D) `500`

<details><summary>Answer</summary>

**B.** The cursor does not store the sorting. → [Expert](expert.en.md)

</details>

## 10. 🔴 Does base64 protect the cursor contents?

<details><summary>Answer</summary>

No, it is only an encoding; protection needs a signature or encryption. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how to choose a key for a full walk over a changing collection?

<details><summary>Key points of the answer</summary>

- The key is immutable and unique.
- Creation time plus `id`.
- Changes made after the walk are obtained by a separate mechanism.

</details>
