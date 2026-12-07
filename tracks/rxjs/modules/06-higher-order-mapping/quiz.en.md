---
title: "Quiz: 06 · Higher-order mapping"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 06 · Higher-order mapping

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Three quick clicks with `exhaustMap` and a slow request give:

- A) None
- B) One request
- C) Three requests
- D) Two requests

<details><summary>Answer</summary>

**B.** The others are dropped.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Saves must happen in order:

- A) `mergeMap`
- B) `exhaustMap`
- C) `concatMap`
- D) `switchMap`

<details><summary>Answer</summary>

**C.** A queue.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A request fails and `catchError` follows `switchMap`:

- A) It keeps accepting values
- B) The request is retried
- C) The error is ignored
- D) The outer stream ends

<details><summary>Answer</summary>

**D.** The replacement takes over the pipeline.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `mergeMap(f, 2)` with five values of 100 ms each:

- A) Done in 300 ms
- B) Done in 500 ms
- C) Done in 100 ms
- D) Only two results

<details><summary>Answer</summary>

**A.** Three waves.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `concatMap` with an inner `interval` without `take`:

- A) An error
- B) The next value never starts
- C) Everything runs in parallel
- D) The old one is cancelled

<details><summary>Answer</summary>

**B.** The queue waits for completion.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `from([1,2,3]).pipe(switchMap(x => of(x)))` emits:

- A) 1
- B) Nothing
- C) 1 2 3
- D) 3

<details><summary>Answer</summary>

**C.** A synchronous inner emits before the next value.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `groupBy` emits:

- A) Arrays
- B) A `Map`
- C) Key-value pairs
- D) Streams with a key

<details><summary>Answer</summary>

**D.** They are flattened.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Which operator follows a `next` link through pages?

- A) `expand`
- B) `groupBy`
- C) `zip`
- D) `scan`

<details><summary>Answer</summary>

**A.** Each result is fed back.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An endless inner stream and a completed source:

- A) It cancels the inner
- B) The result never completes
- C) It completes with the source
- D) It errors

<details><summary>Answer</summary>

**B.** It waits for inner streams.
→ [Expert theory](expert.en.md)

</details>
