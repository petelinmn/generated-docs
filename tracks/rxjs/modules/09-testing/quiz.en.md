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
updated: 2026-12-07
---

# Quiz: 09 · Testing streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `cold('-a|')`: the value arrives after:

- A) 1 ms after the test starts, regardless of subscribing
- B) 1 ms after subscribing
- C) 10 ms
- D) Immediately

<details><summary>Answer</summary>

**B.** Cold counts from subscription.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `(a|)` mean?

- A) An optional value
- B) An error
- C) A value and completion in one frame
- D) Two values

<details><summary>Answer</summary>

**C.** A group.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A test asserts in `subscribe` after `delay(100)` and does not wait:

- A) It fails on timeout
- B) It waits by itself
- C) It does not compile
- D) It passes having checked nothing

<details><summary>Answer</summary>

**D.** The callback has not run.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 How to verify the old request was cancelled?

- A) `expectSubscriptions`
- B) `toArray`
- C) `delay`
- D) `console.log`

<details><summary>Answer</summary>

**A.** The `!` is visible.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `hot('a-^-b|')`: what does the subscriber see?

- A) Nothing
- B) `b` and completion
- C) `a`, `b` and completion
- D) Only `a`

<details><summary>Answer</summary>

**B.** `a` preceded the subscription.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What makes code more testable?

- A) Nested `subscribe` calls
- B) `setTimeout` inside `map`
- C) Sources are passed in as parameters
- D) A global `Subject`

<details><summary>Answer</summary>

**C.** A `cold` stream can be substituted.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `from(Promise.resolve(1))` inside `run`:

- A) It arrives at frame 0
- B) It arrives at frame 1
- C) It is a type error
- D) The value arrives after `run` returns

<details><summary>Answer</summary>

**D.** A microtask.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Spaces inside a diagram in `run`:

- A) Are ignored
- B) Count as a frame
- C) Mean a 10 ms pause
- D) Are forbidden

<details><summary>Answer</summary>

**A.** They are for alignment.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 How to test `interval` without `take`?

- A) It is impossible
- B) With an unsubscription diagram
- C) Wait for completion
- D) With `lastValueFrom`

<details><summary>Answer</summary>

**B.** `^ … !`.
→ [Expert theory](expert.en.md)

</details>
