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
updated: 2026-12-07
---

# Quiz: 02 · Creating streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `from('hi')` emits:

- A) Nothing
- B) `h`, then `i`
- C) `hi`
- D) An error

<details><summary>Answer</summary>

**B.** A string is iterable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A click before subscribing to `fromEvent`:

- A) Arrives on subscribe
- B) Causes an error
- C) Is lost
- D) Is buffered

<details><summary>Answer</summary>

**C.** There is no listener yet.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `of(config)` after the variable changes emits:

- A) The new one
- B) `undefined`
- C) Both
- D) The old value

<details><summary>Answer</summary>

**D.** The argument was evaluated at creation.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Two subscriptions to `defer(() => request())`:

- A) Two requests
- B) One request
- C) None
- D) An error

<details><summary>Answer</summary>

**A.** The factory runs for each.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Unsubscribing from `fromFetch` before the response:

- A) Completes with a value
- B) Aborts the request
- C) Does nothing
- D) Retries

<details><summary>Answer</summary>

**B.** It uses an `AbortController`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `timer(0, 150).pipe(take(2))` emits at:

- A) 0 and 0 ms
- B) 150 and 150 ms
- C) 0 and 150 ms
- D) 150 and 300 ms

<details><summary>Answer</summary>

**C.** The initial delay is 0.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `range(5, 3)` emits:

- A) 5 4 3
- B) Nothing
- C) 3 4 5
- D) 5 6 7

<details><summary>Answer</summary>

**D.** Start and count.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `iif(c, from(request()), of(1))`: when does `request()` run?

- A) At creation, always
- B) Only if `c` is true
- C) On subscribe
- D) Never

<details><summary>Answer</summary>

**A.** Arguments are evaluated up front.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Subscribing again to `from(generator())`:

- A) Receives the last
- B) Receives no values
- C) Receives all again
- D) Throws

<details><summary>Answer</summary>

**B.** The iterator is exhausted.
→ [Expert theory](expert.en.md)

</details>
