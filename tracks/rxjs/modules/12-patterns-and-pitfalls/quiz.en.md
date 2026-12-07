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
updated: 2026-12-07
---

# Quiz: 12 · Patterns and pitfalls

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does `takeUntil(destroy$)` go?

- A) Anywhere
- B) At the end of `pipe`
- C) At the start
- D) Inside `map`

<details><summary>Answer</summary>

**B.** Otherwise inner streams survive.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where do side effects belong?

- A) In `filter`
- B) In `distinctUntilChanged`
- C) In `tap` or `subscribe`
- D) In `map`

<details><summary>Answer</summary>

**C.** Transformations should be pure.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `combineLatest` with a source that has emitted nothing:

- A) Uses `undefined`
- B) Errors
- C) Completes
- D) Emits nothing

<details><summary>Answer</summary>

**D.** `startWith` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `takeUntil(a$)` before `switchMap(() => interval(10))`, then `a$` fires:

- A) The interval keeps ticking
- B) Everything stops
- C) An error
- D) The interval restarts

<details><summary>Answer</summary>

**A.** Only the outer one completed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `from(fetchData())` without subscribing:

- A) Sent on subscription
- B) The request is already sent
- C) No request is sent
- D) An error

<details><summary>Answer</summary>

**B.** The function was called.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `EMPTY.pipe(first())`:

- A) `undefined`
- B) It hangs
- C) An `EmptyError`
- D) Completion

<details><summary>Answer</summary>

**C.** `first` requires a value.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `actions$.pipe(scan(...))` without `shareReplay`, two subscribers:

- A) The state is shared
- B) The second errors
- C) Only the first gets values
- D) Each accumulates separately

<details><summary>Answer</summary>

**D.** `scan` runs per subscription.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `takeWhile(p, true)` differs in that:

- A) It passes the value that failed the test
- B) It inverts the test
- C) It does not complete
- D) It takes only the first

<details><summary>Answer</summary>

**A.** `inclusive`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `subscribe(async (v) => await save(v))`:

- A) It does not compile
- B) Saves do not wait for each other
- C) They run one by one
- D) Errors reach `error`

<details><summary>Answer</summary>

**B.** The promise is ignored; use `concatMap`.
→ [Expert theory](expert.en.md)

</details>
