---
title: "Quiz: 12 · Patterns and pitfalls"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 12 · Patterns and pitfalls

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which set suits search as you type?

- A) `toArray`, `exhaustMap`
- B) `debounceTime`, `distinctUntilChanged`, `switchMap`
- C) `throttleTime`, `scan`, `mergeMap`
- D) `delay`, `concatMap`

<details><summary>Answer</summary>

**B.** Pause, duplicates, cancellation.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does `takeUntil(destroy$)` go?

- A) Inside `map`
- B) Anywhere
- C) At the end of `pipe`
- D) At the start

<details><summary>Answer</summary>

**C.** Otherwise inner streams survive.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where do side effects belong?

- A) In `map`
- B) In `filter`
- C) In `distinctUntilChanged`
- D) In `tap` or `subscribe`

<details><summary>Answer</summary>

**D.** Transformations should be pure.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `combineLatest` with a source that has emitted nothing:

- A) Emits nothing
- B) Uses `undefined`
- C) Errors
- D) Completes

<details><summary>Answer</summary>

**A.** `startWith` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `takeUntil(a$)` before `switchMap(() => interval(10))`, then `a$` fires:

- A) The interval restarts
- B) The interval keeps ticking
- C) Everything stops
- D) An error

<details><summary>Answer</summary>

**B.** Only the outer one completed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `from(fetchData())` without subscribing:

- A) An error
- B) Sent on subscription
- C) The request is already sent
- D) No request is sent

<details><summary>Answer</summary>

**C.** The function was called.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `EMPTY.pipe(first())`:

- A) Completion
- B) `undefined`
- C) It hangs
- D) An `EmptyError`

<details><summary>Answer</summary>

**D.** `first` requires a value.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `actions$.pipe(scan(...))` without `shareReplay`, two subscribers:

- A) Each accumulates separately
- B) The state is shared
- C) The second errors
- D) Only the first gets values

<details><summary>Answer</summary>

**A.** `scan` runs per subscription.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `takeWhile(p, true)` differs in that:

- A) It takes only the first
- B) It passes the value that failed the test
- C) It inverts the test
- D) It does not complete

<details><summary>Answer</summary>

**B.** `inclusive`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `subscribe(async (v) => await save(v))`:

- A) Errors reach `error`
- B) It does not compile
- C) Saves do not wait for each other
- D) They run one by one

<details><summary>Answer</summary>

**C.** The promise is ignored; use `concatMap`.
→ [Expert theory](expert.en.md)

</details>
