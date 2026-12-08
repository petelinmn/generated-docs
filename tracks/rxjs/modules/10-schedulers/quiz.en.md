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
updated: 2026-12-08
---

# Quiz: 10 · Schedulers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `of(1).subscribe(console.log); console.log('x')` prints:

- A) Random order
- B) 1 then x
- C) x then 1
- D) Only x

<details><summary>Answer</summary>

**B.** It is synchronous.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which scheduler uses microtasks?

- A) `queueScheduler`
- B) `animationFrameScheduler`
- C) `asapScheduler`
- D) `asyncScheduler`

<details><summary>Answer</summary>

**C.** Like promises.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which scheduler does `interval` use by default?

- A) `asapScheduler`
- B) `queueScheduler`
- C) None
- D) `asyncScheduler`

<details><summary>Answer</summary>

**D.** Timers.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A `tap` above `observeOn(asyncScheduler)`:

- A) Runs synchronously
- B) Runs on a timer
- C) Does not run
- D) Runs twice

<details><summary>Answer</summary>

**A.** It affects only downstream.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `subscribeOn(asyncScheduler)` at the end of a `pipe`:

- A) It is an error
- B) The source still starts later
- C) Affects only later operators
- D) Has no effect

<details><summary>Answer</summary>

**B.** It defers the subscription.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does `observeOn` move computation to another thread?

- A) Only with `asap`
- B) Only in Node
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** There is one thread.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What replaces `of(1, 2, asyncScheduler)`?

- A) `defer`
- B) `timer(2)`
- C) `observeOn` inside `of`
- D) `scheduled([1, 2], asyncScheduler)`

<details><summary>Answer</summary>

**D.** The argument is deprecated.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Order of `async`, `asap`, `queue` scheduled in a row:

- A) queue, asap, async
- B) async, asap, queue
- C) asap, queue, async
- D) queue, async, asap

<details><summary>Answer</summary>

**A.** Stack, microtasks, timers.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `VirtualTimeScheduler` without `flush`:

- A) It errors
- B) Nothing runs
- C) Runs immediately
- D) Runs on real time

<details><summary>Answer</summary>

**B.** Time is advanced manually.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How does recursion via `queueScheduler` differ from direct?

- A) It uses timers
- B) It cannot be cancelled
- C) The stack does not grow
- D) It runs in parallel

<details><summary>Answer</summary>

**C.** A queue.
→ [Expert theory](expert.en.md)

</details>
