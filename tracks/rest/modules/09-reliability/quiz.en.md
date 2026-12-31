---
title: "Quiz: 09 · Reliability"
lang: en
track: rest
kind: module
doc: quiz
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Reliability

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A payment retry with the same key and body gives:

- A) a second payment
- B) the stored response
- C) `422`
- D) `429`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 The same key, another amount:

- A) `201`
- B) `409`
- C) `422`
- D) `500`

<details><summary>Answer</summary>

**C.** → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `202` mean?

<details><summary>Answer</summary>

The request is accepted, the work is not done yet. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `Retry-After: 10` say?

<details><summary>Answer</summary>

Retry no sooner than in 10 seconds. → [Basics](basics.en.md)

</details>

## 5. 🟡 What may be retried unchanged after a pause?

- [ ] A) `503`
- [ ] B) `422`
- [ ] C) `429`
- [ ] D) `403`

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Three layers with three attempts. How many requests arrive in the worst case?

- A) 3
- B) 9
- C) 27
- D) 6

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which algorithm allows a burst at a given average rate?

<details><summary>Answer</summary>

Token bucket. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```python
if not store.has(key):
    charge(card)
    store.save(key)
```

<details><summary>Answer</summary>

Two requests pass the check at once; a failure after charging leaves no trace. The key is claimed atomically before charging. → [Basics](basics.en.md)

</details>

## 9. 🔴 What happens on the training server after a request with a key and the body `oops`?

- A) the key is free
- B) the key stays claimed
- C) an empty payment is created
- D) the server exits

<details><summary>Answer</summary>

**B.** Further retries get `409`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Is `Idempotency-Key` a standard?

<details><summary>Answer</summary>

No, it is an IETF draft; details differ between APIs. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: the server crashed between charging the money and saving the result. What to do?

<details><summary>Key points of the answer</summary>

- The "running" record was created in advance and survives a restart.
- The gateway got a key by which the outcome can be learned.
- A background reconciliation finishes the records.

</details>
