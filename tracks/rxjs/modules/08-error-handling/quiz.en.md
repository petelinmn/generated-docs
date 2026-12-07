---
title: "Quiz: 08 · Error handling"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 08 · Error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `catchError(() => EMPTY)` gives:

- A) A hanging stream
- B) Only `complete`
- C) `error`
- D) `undefined` and `complete`

<details><summary>Answer</summary>

**B.** `EMPTY` completes immediately.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `try/catch` around `subscribe` with no `error` handler:

- A) Catches synchronous ones only
- B) Calls `complete`
- C) Does not catch the error
- D) Catches it

<details><summary>Answer</summary>

**C.** It is rethrown later.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `catchError(...)` followed by `retry(2)`:

- A) Two retries
- B) Three retries
- C) A compile error
- D) No retries happen

<details><summary>Answer</summary>

**D.** The error is already replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `retry({count: 3, delay: (e, n) => timer(100 * 2 ** (n - 1))})`, the pauses:

- A) 100, 200, 400
- B) 100, 100, 100
- C) 200, 400, 800
- D) 0, 100, 200

<details><summary>Answer</summary>

**A.** `retryCount` starts at 1.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `timeout({ first: 200 })` with an answer after 500 ms:

- A) The request is retried
- B) A `TimeoutError` after 200 ms
- C) The value arrives later
- D) `complete` with no value

<details><summary>Answer</summary>

**B.** The limit is exceeded.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Retry a `POST` that creates an order?

- A) `finalize` is enough
- B) `timeout` is enough
- C) Only with idempotency
- D) Always

<details><summary>Answer</summary>

**C.** Otherwise duplicates.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `repeat(3)` over `of(1)` emits:

- A) 1 four times
- B) 1 once
- C) Forever
- D) 1 three times

<details><summary>Answer</summary>

**D.** `count` is the total number of subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `catchError((e, caught) => caught)` with a persistent error:

- A) Endless retries
- B) One retry
- C) The error propagates
- D) Completion

<details><summary>Answer</summary>

**A.** `caught` is the same stream.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Where is the error after `materialize`?

- A) In `finalize`
- B) In `next` as a notification
- C) In `error`
- D) It is lost

<details><summary>Answer</summary>

**B.** A notification value.
→ [Expert theory](expert.en.md)

</details>
