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
updated: 2026-12-08
---

# Quiz: 03 · Basic operators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `of(1,2,3).pipe(scan((a,x)=>a+x,0))` emit?

- A) 1 2 3
- B) 1 3 6
- C) 6
- D) 0 1 3 6

<details><summary>Answer</summary>

**B.** Every running total.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `reduce` on `interval(100)`:

- A) Emits the first
- B) Errors
- C) Emits nothing
- D) Emits every 100 ms

<details><summary>Answer</summary>

**C.** It waits for completion.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 In `of(1,2).pipe(tap(A), tap(B))` the order is:

- A) A1 A2 B1 B2
- B) B1 A1 B2 A2
- C) Undefined
- D) A1 B1 A2 B2

<details><summary>Answer</summary>

**D.** A value travels the whole pipeline.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `EMPTY.pipe(first())` gives:

- A) An `EmptyError`
- B) Completion
- C) `undefined`
- D) Silence

<details><summary>Answer</summary>

**A.** `first` requires a value.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `of(1,1,2,1).pipe(distinctUntilChanged())`:

- A) 2
- B) 1 2 1
- C) 1 2
- D) 1 1 2 1

<details><summary>Answer</summary>

**B.** Neighbours are compared.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `takeWhile(x => x < 3, true)` on 1 2 3 4:

- A) 3 4
- B) 1 2 3 4
- C) 1 2 3
- D) 1 2

<details><summary>Answer</summary>

**C.** The second argument includes the failing one.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `takeUntil(stop$)`: what happens when `stop$` emits?

- A) An error
- B) It pauses
- C) The value joins the stream
- D) The stream completes

<details><summary>Answer</summary>

**D.** The source is unsubscribed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A counter in an outer variable inside `map`, subscribed twice:

- A) The state is shared
- B) Each has its own
- C) It resets
- D) An error

<details><summary>Answer</summary>

**A.** One closure serves all subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `of(5,6).pipe(scan((a,x)=>a+x))` with no seed:

- A) 5 6
- B) 5 11
- C) 11
- D) 0 5 11

<details><summary>Answer</summary>

**B.** The first value passes through.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `ignoreElements()` lets through:

- A) Everything
- B) Nothing
- C) Only `error` and `complete`
- D) Only `next`

<details><summary>Answer</summary>

**C.** Values are dropped.
→ [Expert theory](expert.en.md)

</details>
