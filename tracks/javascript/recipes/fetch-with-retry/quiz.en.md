---
title: "Quiz: Fetch with retries"
lang: en
track: javascript
kind: recipe
doc: quiz
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Fetch with retries

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `fetch` do on status 503?

- A) Returns `null`
- B) Returns a response, `res.ok === false`
- C) Throws an exception
- D) Retries itself

<details><summary>Answer</summary>

**B.** An exception only on a network failure.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to limit the request time?

- A) `setTimeout` around `fetch` without cancelling
- B) You cannot
- C) `signal: AbortSignal.timeout(ms)`
- D) `timeout: ms` in `fetch`

<details><summary>Answer</summary>

**C.** Without cancelling the request stays hanging.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which error on a timeout?

- A) `RangeError`
- B) `SyntaxError`
- C) `EvalError`
- D) `TimeoutError`

<details><summary>Answer</summary>

**D.** The error name is handy to check on a retry.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which errors should not be retried?

- A) 404 and 400
- B) 503
- C) 502
- D) Network failures

<details><summary>Answer</summary>

**A.** A retry will not fix client errors.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does jitter give?

- A) Nothing
- B) Spreads retries of different clients in time
- C) Speeds up the request
- D) Compresses the response

<details><summary>Answer</summary>

**B.** Without it failed clients retry in sync.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which is more important: `Retry-After` or your own pause?

- A) A random choice
- B) No difference
- C) The server's `Retry-After` (with a cap)
- D) Your own pause

<details><summary>Answer</summary>

**C.** The server knows when it will be ready.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to combine a user cancel and a timeout?

- A) `Promise.all`
- B) Two `fetch` calls
- C) Impossible
- D) `AbortSignal.any`

<details><summary>Answer</summary>

**D.** The first of the signals fires.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When is it safe to retry POST?

- A) With an idempotency key
- B) Always
- C) Never
- D) Only on 404

<details><summary>Answer</summary>

**A.** Otherwise duplicates are possible.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is a retry storm?

- A) Traffic compression
- B) An avalanche of retries on several layers
- C) A DNS error
- D) A kind of timeout

<details><summary>Answer</summary>

**B.** 3×3×3 = 27 requests instead of one.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does a circuit breaker do?

- A) Caches responses
- B) Encrypts requests
- C) Temporarily stops calls to a failing service
- D) Increases the attempts

<details><summary>Answer</summary>

**C.** Gives the service time to recover.
→ [Expert theory](expert.en.md)

</details>
