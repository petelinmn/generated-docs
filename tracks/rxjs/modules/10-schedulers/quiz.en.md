---
title: "Quiz: 10 · Schedulers"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 10 · Schedulers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which scheduler uses microtasks?

- A) `animationFrameScheduler`
- B) `asapScheduler`
- C) `asyncScheduler`
- D) `queueScheduler`

<details><summary>Answer</summary>

**B.** Like promises.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which scheduler does `interval` use by default?

- A) `queueScheduler`
- B) None
- C) `asyncScheduler`
- D) `asapScheduler`

<details><summary>Answer</summary>

**C.** Timers.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A `tap` above `observeOn(asyncScheduler)`:

- A) Runs on a timer
- B) Does not run
- C) Runs twice
- D) Runs synchronously

<details><summary>Answer</summary>

**D.** It affects only downstream.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `subscribeOn(asyncScheduler)` at the end of a `pipe`:

- A) The source still starts later
- B) Affects only later operators
- C) Has no effect
- D) It is an error

<details><summary>Answer</summary>

**A.** It defers the subscription.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Does `observeOn` move computation to another thread?

- A) Only in Node
- B) No
- C) Yes
- D) Only with `asap`

<details><summary>Answer</summary>

**B.** There is one thread.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What replaces `of(1, 2, asyncScheduler)`?

- A) `timer(2)`
- B) `observeOn` inside `of`
- C) `scheduled([1, 2], asyncScheduler)`
- D) `defer`

<details><summary>Answer</summary>

**C.** The argument is deprecated.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Order of `async`, `asap`, `queue` scheduled in a row:

- A) async, asap, queue
- B) asap, queue, async
- C) queue, async, asap
- D) queue, asap, async

<details><summary>Answer</summary>

**D.** Stack, microtasks, timers.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `VirtualTimeScheduler` without `flush`:

- A) Nothing runs
- B) Runs immediately
- C) Runs on real time
- D) It errors

<details><summary>Answer</summary>

**A.** Time is advanced manually.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 How does recursion via `queueScheduler` differ from direct?

- A) It cannot be cancelled
- B) The stack does not grow
- C) It runs in parallel
- D) It uses timers

<details><summary>Answer</summary>

**B.** A queue.
→ [Expert theory](expert.en.md)

</details>
