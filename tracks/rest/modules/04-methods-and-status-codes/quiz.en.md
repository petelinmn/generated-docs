---
title: "Quiz: 04 · Methods and status codes"
lang: en
track: rest
kind: module
doc: quiz
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · Methods and status codes

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 PUT differs in that it

- A) always creates a new resource
- B) sends the state of a resource as a whole
- C) has no body
- D) is not idempotent

<details><summary>Answer</summary>

**B.** It replaces or creates at a known address and is idempotent. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does this Merge Patch do?

```text
{"price": 500, "note": null}
```

<details><summary>Answer</summary>

Sets the price to 500 and removes the `note` field; the other fields do not change. → [Basics](basics.en.md)

</details>

## 3. 🟢 PUT to a free address created a product. Code?

- A) `200`
- B) `201`
- C) `202`
- D) `204`

<details><summary>Answer</summary>

**B.** The resource appeared for the first time. → [Basics](basics.en.md)

</details>

## 4. 🟢 The body is parsed, but the price is required and the patch removes it. Code?

- A) `404`
- B) `415`
- C) `422`
- D) `500`

<details><summary>Answer</summary>

**C.** The data is not allowed in meaning. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does 412 mean?

- A) a precondition of the request was not met
- B) the format is not supported
- C) the body is too large
- D) the resource was removed

<details><summary>Answer</summary>

**A.** For example, the mark in `If-Match` is stale. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select what is impossible in Merge Patch

- [ ] A) changing one array element
- [ ] B) changing a nested field
- [ ] C) storing the value `null`
- [ ] D) removing a field

<details><summary>Answer</summary>

**A, C.** Nested objects are merged, removal is done with `null`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A 202 response means that

- A) the operation finished successfully
- B) the operation is accepted, the outcome unknown
- C) the operation is rejected
- D) a resource was created

<details><summary>Answer</summary>

**B.** The outcome is read from the job resource. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a failed test operation in JSON Patch do?

<details><summary>Answer</summary>

It cancels the whole patch: no operation is applied. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is the result?

```text
target: {"tags": ["a", "b"], "meta": {"x": 1, "y": 2}}
patch:  {"tags": ["c"], "meta": {"x": null}}
```

<details><summary>Answer</summary>

```text
{"tags": ["c"], "meta": {"y": 2}}
```

The array is replaced, the object is merged, `null` removes the key. → [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug

```python
for name, value in body.items():
    setattr(user, name, value)
```

<details><summary>Answer</summary>

The client can change any field, for example `is_admin`. An explicit list of allowed ones is needed. → [Advanced](advanced.en.md)

</details>

## 11. 🔴 Open question: how to express "pay for an order" — a PATCH of the status or a POST to a subresource?

<details><summary>Key points of a good answer</summary>

- Payment has its own data, permissions and side effects.
- A subresource keeps a history of attempts.
- A status `PATCH` opens forbidden transitions to the client.
- Repetition is protected with an idempotency key.

</details>
