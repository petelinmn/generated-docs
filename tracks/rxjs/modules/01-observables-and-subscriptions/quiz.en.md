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
updated: 2026-12-08
---

# Quiz: 01 · Observables and subscriptions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `new Observable(fn)` do without a subscription?

- A) Throws
- B) Nothing
- C) Calls `fn` once
- D) Calls `fn` asynchronously

<details><summary>Answer</summary>

**B.** Subscribing runs the producer.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Two `subscribe` calls on a cold stream:

- A) The second gets a cache
- B) An error
- C) Two executions
- D) One shared

<details><summary>Answer</summary>

**C.** Each subscription is independent.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `next(3)` after `complete()`:

- A) Is delivered
- B) Triggers `error`
- C) Restarts the stream
- D) Is ignored

<details><summary>Answer</summary>

**D.** The stream is closed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Output order of `log('a'); of('b').subscribe(log); log('c')`:

- A) a b c
- B) a c b
- C) b a c
- D) c a b

<details><summary>Answer</summary>

**A.** `of` emits synchronously.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `throwError(...).subscribe()` inside `try`:

- A) Nothing else happens
- B) `catch` does not run
- C) `catch` catches it
- D) The error is lost

<details><summary>Answer</summary>

**B.** The throw is deferred.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `lastValueFrom` of an endless stream:

- A) Rejects at once
- B) Returns `undefined`
- C) Never settles
- D) Returns the first

<details><summary>Answer</summary>

**C.** It waits for `complete`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Calling `unsubscribe()` twice:

- A) Throws
- B) Runs teardown again
- C) Resubscribes
- D) Does nothing

<details><summary>Answer</summary>

**D.** It is already closed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A looping producer ignoring `closed`, with `take(1)`:

- A) The loop runs to the end
- B) It stops after the first
- C) It throws
- D) It always hangs

<details><summary>Answer</summary>

**A.** JavaScript does not interrupt a function.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Unsubscribing from `from(fetchPromise)`:

- A) Repeats the request
- B) Does not cancel the request
- C) Cancels the request
- D) Rejects the promise

<details><summary>Answer</summary>

**B.** A promise cannot be cancelled.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `source$.subscribe(() => sub.unsubscribe())` on a synchronous source:

- A) It receives nothing
- B) It unsubscribes before the first value
- C) `sub` is not initialized yet, so it fails
- D) It works

<details><summary>Answer</summary>

**C.** Assignment happens after `subscribe` returns.
→ [Expert theory](expert.en.md)

</details>
