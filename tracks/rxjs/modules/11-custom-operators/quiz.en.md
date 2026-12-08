---
title: "Quiz: 11 · Custom operators and internals"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 11 · Custom operators and internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The simplest custom operator from `map` and `filter`:

- A) `Observable.prototype`
- B) `pipe(map(...), filter(...))`
- C) `new Subject()`
- D) An `Observable` subclass

<details><summary>Answer</summary>

**B.** Composition.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Does `source$.pipe(map(f))` change `source$`?

- A) Only after subscribing
- B) Only for a `Subject`
- C) No, it returns a new one
- D) Yes

<details><summary>Answer</summary>

**C.** Immutability.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The type of an operator keeping the value type:

- A) `Observer<T>`
- B) `Subject<T>`
- C) `Subscription`
- D) `MonoTypeOperatorFunction<T>`

<details><summary>Answer</summary>

**D.** As named.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `let i = 0` outside `map` in an operator factory, two subscriptions:

- A) The counter is shared
- B) Each has its own
- C) A type error
- D) It resets itself

<details><summary>Answer</summary>

**A.** Created once.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What to return from `new Observable` with `setInterval`?

- A) Nothing
- B) A function calling `clearInterval`
- C) The timer id
- D) `true`

<details><summary>Answer</summary>

**B.** Teardown.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A synchronous loop in `new Observable` with `take(2)`:

- A) It throws
- B) It returns 2 values and aborts
- C) The loop goes on unless `closed` is checked
- D) It stops by itself

<details><summary>Answer</summary>

**C.** JavaScript does not interrupt a function.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `a$.pipe(A, B).subscribe()`: who subscribes first?

- A) A
- B) The source
- C) All at once
- D) B

<details><summary>Answer</summary>

**D.** Bottom-up.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 The source is 10 times faster than a `concatMap` consumer:

- A) A queue grows
- B) The source slows down
- C) Values are lost
- D) An error

<details><summary>Answer</summary>

**A.** There is no backpressure.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What pulls values on the consumer's request?

- A) `fromEvent`
- B) An async generator with `for await`
- C) `interval`
- D) `Subject`

<details><summary>Answer</summary>

**B.** The pull model.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An exception in a subscriber's `next` goes:

- A) To `complete`
- B) Nowhere
- C) To the global handler
- D) To its own `error`

<details><summary>Answer</summary>

**C.** It is not part of the stream.
→ [Expert theory](expert.en.md)

</details>
