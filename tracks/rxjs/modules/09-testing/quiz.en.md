---
title: "Quiz: 09 · Testing streams"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 09 · Testing streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to test `of(1,2).pipe(map(x => x*2))`?

- A) It cannot be tested
- B) `toArray` and compare
- C) Only a marble test
- D) `setTimeout` and compare

<details><summary>Answer</summary>

**B.** The stream is synchronous.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `cold('-a|')`: the value arrives after:

- A) Immediately
- B) 1 ms after the test starts, regardless of subscribing
- C) 1 ms after subscribing
- D) 10 ms

<details><summary>Answer</summary>

**C.** Cold counts from subscription.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `(a|)` mean?

- A) Two values
- B) An optional value
- C) An error
- D) A value and completion in one frame

<details><summary>Answer</summary>

**D.** A group.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A test asserts in `subscribe` after `delay(100)` and does not wait:

- A) It passes having checked nothing
- B) It fails on timeout
- C) It waits by itself
- D) It does not compile

<details><summary>Answer</summary>

**A.** The callback has not run.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How to verify the old request was cancelled?

- A) `console.log`
- B) `expectSubscriptions`
- C) `toArray`
- D) `delay`

<details><summary>Answer</summary>

**B.** The `!` is visible.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `hot('a-^-b|')`: what does the subscriber see?

- A) Only `a`
- B) Nothing
- C) `b` and completion
- D) `a`, `b` and completion

<details><summary>Answer</summary>

**C.** `a` preceded the subscription.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What makes code more testable?

- A) A global `Subject`
- B) Nested `subscribe` calls
- C) `setTimeout` inside `map`
- D) Sources are passed in as parameters

<details><summary>Answer</summary>

**D.** A `cold` stream can be substituted.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `from(Promise.resolve(1))` inside `run`:

- A) The value arrives after `run` returns
- B) It arrives at frame 0
- C) It arrives at frame 1
- D) It is a type error

<details><summary>Answer</summary>

**A.** A microtask.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Spaces inside a diagram in `run`:

- A) Are forbidden
- B) Are ignored
- C) Count as a frame
- D) Mean a 10 ms pause

<details><summary>Answer</summary>

**B.** They are for alignment.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to test `interval` without `take`?

- A) With `lastValueFrom`
- B) It is impossible
- C) With an unsubscription diagram
- D) Wait for completion

<details><summary>Answer</summary>

**C.** `^ … !`.
→ [Expert theory](expert.en.md)

</details>
