---
title: "Quiz: 02 · Creating streams"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 02 · Creating streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `of([1, 2, 3])` calls `next`:

- A) Six times
- B) Once
- C) Three times
- D) Never

<details><summary>Answer</summary>

**B.** The array is one value.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `from('hi')` emits:

- A) An error
- B) Nothing
- C) `h`, then `i`
- D) `hi`

<details><summary>Answer</summary>

**C.** A string is iterable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A click before subscribing to `fromEvent`:

- A) Is buffered
- B) Arrives on subscribe
- C) Causes an error
- D) Is lost

<details><summary>Answer</summary>

**D.** There is no listener yet.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `of(config)` after the variable changes emits:

- A) The old value
- B) The new one
- C) `undefined`
- D) Both

<details><summary>Answer</summary>

**A.** The argument was evaluated at creation.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Two subscriptions to `defer(() => request())`:

- A) An error
- B) Two requests
- C) One request
- D) None

<details><summary>Answer</summary>

**B.** The factory runs for each.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Unsubscribing from `fromFetch` before the response:

- A) Retries
- B) Completes with a value
- C) Aborts the request
- D) Does nothing

<details><summary>Answer</summary>

**C.** It uses an `AbortController`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `timer(0, 150).pipe(take(2))` emits at:

- A) 150 and 300 ms
- B) 0 and 0 ms
- C) 150 and 150 ms
- D) 0 and 150 ms

<details><summary>Answer</summary>

**D.** The initial delay is 0.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `range(5, 3)` emits:

- A) 5 6 7
- B) 5 4 3
- C) Nothing
- D) 3 4 5

<details><summary>Answer</summary>

**A.** Start and count.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `iif(c, from(request()), of(1))`: when does `request()` run?

- A) Never
- B) At creation, always
- C) Only if `c` is true
- D) On subscribe

<details><summary>Answer</summary>

**B.** Arguments are evaluated up front.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Subscribing again to `from(generator())`:

- A) Throws
- B) Receives the last
- C) Receives no values
- D) Receives all again

<details><summary>Answer</summary>

**C.** The iterator is exhausted.
→ [Expert theory](expert.en.md)

</details>
