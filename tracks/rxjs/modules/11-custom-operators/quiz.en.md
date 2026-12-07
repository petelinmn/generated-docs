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
updated: 2026-12-07
---

# Quiz: 11 · Custom operators and internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Does `source$.pipe(map(f))` change `source$`?

- A) Only for a `Subject`
- B) No, it returns a new one
- C) Yes
- D) Only after subscribing

<details><summary>Answer</summary>

**B.** Immutability.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The type of an operator keeping the value type:

- A) `Subject<T>`
- B) `Subscription`
- C) `MonoTypeOperatorFunction<T>`
- D) `Observer<T>`

<details><summary>Answer</summary>

**C.** As named.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `let i = 0` outside `map` in an operator factory, two subscriptions:

- A) Each has its own
- B) A type error
- C) It resets itself
- D) The counter is shared

<details><summary>Answer</summary>

**D.** Created once.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 What to return from `new Observable` with `setInterval`?

- A) A function calling `clearInterval`
- B) The timer id
- C) `true`
- D) Nothing

<details><summary>Answer</summary>

**A.** Teardown.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A synchronous loop in `new Observable` with `take(2)`:

- A) It returns 2 values and aborts
- B) The loop goes on unless `closed` is checked
- C) It stops by itself
- D) It throws

<details><summary>Answer</summary>

**B.** JavaScript does not interrupt a function.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🔴 `a$.pipe(A, B).subscribe()`: who subscribes first?

- A) The source
- B) All at once
- C) B
- D) A

<details><summary>Answer</summary>

**C.** Bottom-up.
→ [Expert theory](expert.en.md)

</details>

## 7. 🔴 The source is 10 times faster than a `concatMap` consumer:

- A) The source slows down
- B) Values are lost
- C) An error
- D) A queue grows

<details><summary>Answer</summary>

**D.** There is no backpressure.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What pulls values on the consumer's request?

- A) An async generator with `for await`
- B) `interval`
- C) `Subject`
- D) `fromEvent`

<details><summary>Answer</summary>

**A.** The pull model.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An exception in a subscriber's `next` goes:

- A) Nowhere
- B) To the global handler
- C) To its own `error`
- D) To `complete`

<details><summary>Answer</summary>

**B.** It is not part of the stream.
→ [Expert theory](expert.en.md)

</details>
