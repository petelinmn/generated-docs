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
updated: 2026-12-08
---

# Quiz: 06 · Higher-order mapping

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Search as you type: which operator never shows a stale answer?

- A) `map`
- B) `switchMap`
- C) `mergeMap`
- D) `concatMap`

<details><summary>Answer</summary>

**B.** The old request is cancelled.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Three quick clicks with `exhaustMap` and a slow request give:

- A) Two requests
- B) None
- C) One request
- D) Three requests

<details><summary>Answer</summary>

**C.** The others are dropped.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Saves must happen in order:

- A) `switchMap`
- B) `mergeMap`
- C) `exhaustMap`
- D) `concatMap`

<details><summary>Answer</summary>

**D.** A queue.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A request fails and `catchError` follows `switchMap`:

- A) The outer stream ends
- B) It keeps accepting values
- C) The request is retried
- D) The error is ignored

<details><summary>Answer</summary>

**A.** The replacement takes over the pipeline.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `mergeMap(f, 2)` with five values of 100 ms each:

- A) Only two results
- B) Done in 300 ms
- C) Done in 500 ms
- D) Done in 100 ms

<details><summary>Answer</summary>

**B.** Three waves.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `concatMap` with an inner `interval` without `take`:

- A) The old one is cancelled
- B) An error
- C) The next value never starts
- D) Everything runs in parallel

<details><summary>Answer</summary>

**C.** The queue waits for completion.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `from([1,2,3]).pipe(switchMap(x => of(x)))` emits:

- A) 3
- B) 1
- C) Nothing
- D) 1 2 3

<details><summary>Answer</summary>

**D.** A synchronous inner emits before the next value.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `groupBy` emits:

- A) Streams with a key
- B) Arrays
- C) A `Map`
- D) Key-value pairs

<details><summary>Answer</summary>

**A.** They are flattened.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which operator follows a `next` link through pages?

- A) `scan`
- B) `expand`
- C) `groupBy`
- D) `zip`

<details><summary>Answer</summary>

**B.** Each result is fed back.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An endless inner stream and a completed source:

- A) It errors
- B) It cancels the inner
- C) The result never completes
- D) It completes with the source

<details><summary>Answer</summary>

**C.** It waits for inner streams.
→ [Expert theory](expert.en.md)

</details>
