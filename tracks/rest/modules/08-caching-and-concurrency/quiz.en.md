---
title: "Quiz: 08 · Caching and concurrency"
lang: en
track: rest
kind: module
doc: quiz
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Caching and concurrency

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `max-age=60` mean?

- A) the request lasts at most 60 seconds
- B) the copy is fresh for 60 seconds
- C) the resource is deleted in 60 seconds
- D) retry in 60 seconds

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What is in the body of a `304` response?

<details><summary>Answer</summary>

Nothing: the client uses its own copy. → [Basics](basics.en.md)

</details>

## 3. 🟢 `PUT` with an outdated `If-Match` gives:

- A) `304`
- B) `400`
- C) `412`
- D) `428`

<details><summary>Answer</summary>

**C.** → [Basics](basics.en.md)

</details>

## 4. 🟢 When does a server answer `428`?

<details><summary>Answer</summary>

When a required condition was not sent. → [Basics](basics.en.md)

</details>

## 5. 🟡 Which directive forbids storing a response?

- A) `no-cache`
- B) `no-store`
- C) `private`
- D) `max-age=0`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 A response depends on `Accept-Language`. What to add?

<details><summary>Answer</summary>

`Vary: Accept-Language`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select what is true about a `PUT` that passed through a cache

- [ ] A) the cache drops the copy of that address
- [ ] B) all caches in the world learn about the change
- [ ] C) the copy of the list need not be dropped
- [ ] D) `PUT` is cached

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```python
if request.headers["If-Match"] == etag(load(id)):
    save(id, request.body)  # several workers run this
```

<details><summary>Answer</summary>

Another request can slip in between the check and the write. A lock or `UPDATE ... WHERE version = ?` is needed. → [Basics](basics.en.md)

</details>

## 9. 🔴 What does the training server answer to `If-None-Match: W/"5c4e55cb"` when the tag is `"5c4e55cb"`?

- A) `304`, as the RFC requires
- B) `200`, because it compares strings
- C) `412`
- D) `400`

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 10. 🔴 Why can a compressing proxy break a write with `If-Match`?

<details><summary>Answer</summary>

It makes the tag weak, while `If-Match` requires a strong match. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: what to do when dozens of processes keep editing one product and all get `412`?

<details><summary>Key points of the answer</summary>

- Replace overwriting with actions: "decrease the stock by 2".
- Split the resource by rate of change.
- Retries with a pause and a bounded count.

</details>
