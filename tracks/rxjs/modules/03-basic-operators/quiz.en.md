---
title: "Quiz: 03 · Basic operators"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 03 · Basic operators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `reduce` on `interval(100)`:

- A) Errors
- B) Emits nothing
- C) Emits every 100 ms
- D) Emits the first

<details><summary>Answer</summary>

**B.** It waits for completion.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 In `of(1,2).pipe(tap(A), tap(B))` the order is:

- A) B1 A1 B2 A2
- B) Undefined
- C) A1 B1 A2 B2
- D) A1 A2 B1 B2

<details><summary>Answer</summary>

**C.** A value travels the whole pipeline.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `EMPTY.pipe(first())` gives:

- A) Completion
- B) `undefined`
- C) Silence
- D) An `EmptyError`

<details><summary>Answer</summary>

**D.** `first` requires a value.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `of(1,1,2,1).pipe(distinctUntilChanged())`:

- A) 1 2 1
- B) 1 2
- C) 1 1 2 1
- D) 2

<details><summary>Answer</summary>

**A.** Neighbours are compared.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `takeWhile(x => x < 3, true)` on 1 2 3 4:

- A) 1 2 3 4
- B) 1 2 3
- C) 1 2
- D) 3 4

<details><summary>Answer</summary>

**B.** The second argument includes the failing one.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `takeUntil(stop$)`: what happens when `stop$` emits?

- A) It pauses
- B) The value joins the stream
- C) The stream completes
- D) An error

<details><summary>Answer</summary>

**C.** The source is unsubscribed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A counter in an outer variable inside `map`, subscribed twice:

- A) Each has its own
- B) It resets
- C) An error
- D) The state is shared

<details><summary>Answer</summary>

**D.** One closure serves all subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `of(5,6).pipe(scan((a,x)=>a+x))` with no seed:

- A) 5 11
- B) 11
- C) 0 5 11
- D) 5 6

<details><summary>Answer</summary>

**A.** The first value passes through.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `ignoreElements()` lets through:

- A) Nothing
- B) Only `error` and `complete`
- C) Only `next`
- D) Everything

<details><summary>Answer</summary>

**B.** Values are dropped.
→ [Expert theory](expert.en.md)

</details>
