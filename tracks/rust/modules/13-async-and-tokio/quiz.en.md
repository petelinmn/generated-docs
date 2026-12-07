---
title: "Quiz: 13 · Async and Tokio"
lang: en
track: rust
kind: module
doc: quiz
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-07
---

# Quiz: 13 · Async and Tokio

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Two 100 ms sleeps in `join!` take about:

- A) 0 ms
- B) 100 ms
- C) 200 ms
- D) 50 ms

<details><summary>Answer</summary>

**B.** The waits overlap.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `handle.await` of `tokio::spawn` return?

- A) `Option<T>`
- B) `()`
- C) `Result<T, JoinError>`
- D) `T`

<details><summary>Answer</summary>

**C.** The task may have panicked or been cancelled.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A `timeout` fired. What happens to the inner future?

- A) It continues in the background
- B) It is paused until the next `.await`
- C) It panics
- D) It is dropped

<details><summary>Answer</summary>

**D.** Cancellation is a drop.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `drop(handle)` on a task:

- A) The task keeps running
- B) The task is cancelled
- C) A panic
- D) `main` waits for it

<details><summary>Answer</summary>

**A.** Cancelling needs `abort`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A long computation inside an async task should:

- A) Get an `.await`
- B) Move to `spawn_blocking` or a thread pool
- C) Be wrapped in `async`
- D) Run as it is

<details><summary>Answer</summary>

**B.** Otherwise other tasks wait.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a `watch` channel keep?

- A) The first value
- B) Nothing
- C) Only the latest value
- D) All values

<details><summary>Answer</summary>

**C.** It is for state, not events.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A future returns `Pending` without arranging a wake-up:

- A) Is polled on a timer
- B) Panics
- C) Does not compile
- D) May never be polled again

<details><summary>Answer</summary>

**D.** Waking is its duty.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 An `Rc` alive across `.await` inside `tokio::spawn`:

- A) A compile error
- B) A data race
- C) A panic
- D) Works

<details><summary>Answer</summary>

**A.** The future is not `Send`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A `[u8; 1024]` buffer used after `.await`:

- A) Is freed
- B) Is stored inside the future
- C) Stays on the thread stack
- D) Is copied into a `static`

<details><summary>Answer</summary>

**B.** It is part of the machine state.
→ [Expert theory](expert.en.md)

</details>
