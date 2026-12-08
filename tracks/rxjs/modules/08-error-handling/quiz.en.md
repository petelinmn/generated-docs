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
updated: 2026-12-08
---

# Quiz: 08 · Error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `of(1,2,3)` throwing on 2 emits:

- A) Only an error
- B) 1 and an error
- C) 1, 3 and an error
- D) 1, an error and `complete`

<details><summary>Answer</summary>

**B.** An error is terminal.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `catchError(() => EMPTY)` gives:

- A) `undefined` and `complete`
- B) A hanging stream
- C) Only `complete`
- D) `error`

<details><summary>Answer</summary>

**C.** `EMPTY` completes immediately.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `try/catch` around `subscribe` with no `error` handler:

- A) Catches it
- B) Catches synchronous ones only
- C) Calls `complete`
- D) Does not catch the error

<details><summary>Answer</summary>

**D.** It is rethrown later.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `catchError(...)` followed by `retry(2)`:

- A) No retries happen
- B) Two retries
- C) Three retries
- D) A compile error

<details><summary>Answer</summary>

**A.** The error is already replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `retry({count: 3, delay: (e, n) => timer(100 * 2 ** (n - 1))})`, the pauses:

- A) 0, 100, 200
- B) 100, 200, 400
- C) 100, 100, 100
- D) 200, 400, 800

<details><summary>Answer</summary>

**B.** `retryCount` starts at 1.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `timeout({ first: 200 })` with an answer after 500 ms:

- A) `complete` with no value
- B) The request is retried
- C) A `TimeoutError` after 200 ms
- D) The value arrives later

<details><summary>Answer</summary>

**C.** The limit is exceeded.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Retry a `POST` that creates an order?

- A) Always
- B) `finalize` is enough
- C) `timeout` is enough
- D) Only with idempotency

<details><summary>Answer</summary>

**D.** Otherwise duplicates.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `repeat(3)` over `of(1)` emits:

- A) 1 three times
- B) 1 four times
- C) 1 once
- D) Forever

<details><summary>Answer</summary>

**A.** `count` is the total number of subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `catchError((e, caught) => caught)` with a persistent error:

- A) Completion
- B) Endless retries
- C) One retry
- D) The error propagates

<details><summary>Answer</summary>

**B.** `caught` is the same stream.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Where is the error after `materialize`?

- A) It is lost
- B) In `finalize`
- C) In `next` as a notification
- D) In `error`

<details><summary>Answer</summary>

**C.** A notification value.
→ [Expert theory](expert.en.md)

</details>
