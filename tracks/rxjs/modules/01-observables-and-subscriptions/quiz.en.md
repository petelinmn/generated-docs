---
title: "Quiz: 01 · Observables and subscriptions"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 01 · Observables and subscriptions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Two `subscribe` calls on a cold stream:

- A) An error
- B) Two executions
- C) One shared
- D) The second gets a cache

<details><summary>Answer</summary>

**B.** Each subscription is independent.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `next(3)` after `complete()`:

- A) Triggers `error`
- B) Restarts the stream
- C) Is ignored
- D) Is delivered

<details><summary>Answer</summary>

**C.** The stream is closed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Output order of `log('a'); of('b').subscribe(log); log('c')`:

- A) a c b
- B) b a c
- C) c a b
- D) a b c

<details><summary>Answer</summary>

**D.** `of` emits synchronously.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `throwError(...).subscribe()` inside `try`:

- A) `catch` does not run
- B) `catch` catches it
- C) The error is lost
- D) Nothing else happens

<details><summary>Answer</summary>

**A.** The throw is deferred.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `lastValueFrom` of an endless stream:

- A) Returns `undefined`
- B) Never settles
- C) Returns the first
- D) Rejects at once

<details><summary>Answer</summary>

**B.** It waits for `complete`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Calling `unsubscribe()` twice:

- A) Runs teardown again
- B) Resubscribes
- C) Does nothing
- D) Throws

<details><summary>Answer</summary>

**C.** It is already closed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A looping producer ignoring `closed`, with `take(1)`:

- A) It stops after the first
- B) It throws
- C) It always hangs
- D) The loop runs to the end

<details><summary>Answer</summary>

**D.** JavaScript does not interrupt a function.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Unsubscribing from `from(fetchPromise)`:

- A) Does not cancel the request
- B) Cancels the request
- C) Rejects the promise
- D) Repeats the request

<details><summary>Answer</summary>

**A.** A promise cannot be cancelled.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `source$.subscribe(() => sub.unsubscribe())` on a synchronous source:

- A) It unsubscribes before the first value
- B) `sub` is not initialized yet, so it fails
- C) It works
- D) It receives nothing

<details><summary>Answer</summary>

**B.** Assignment happens after `subscribe` returns.
→ [Expert theory](expert.en.md)

</details>
