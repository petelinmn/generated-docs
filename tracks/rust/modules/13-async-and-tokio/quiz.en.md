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
updated: 2026-12-08
---

# Quiz: 13 · Async and Tokio

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A future is created but never awaited. What happens to its body?

- A) Runs on another thread
- B) Never runs
- C) Runs at once
- D) Runs at the end of `main`

<details><summary>Answer</summary>

**B.** Futures are lazy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Two 100 ms sleeps in `join!` take about:

- A) 50 ms
- B) 0 ms
- C) 100 ms
- D) 200 ms

<details><summary>Answer</summary>

**C.** The waits overlap.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `handle.await` of `tokio::spawn` return?

- A) `T`
- B) `Option<T>`
- C) `()`
- D) `Result<T, JoinError>`

<details><summary>Answer</summary>

**D.** The task may have panicked or been cancelled.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A `timeout` fired. What happens to the inner future?

- A) It is dropped
- B) It continues in the background
- C) It is paused until the next `.await`
- D) It panics

<details><summary>Answer</summary>

**A.** Cancellation is a drop.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `drop(handle)` on a task:

- A) `main` waits for it
- B) The task keeps running
- C) The task is cancelled
- D) A panic

<details><summary>Answer</summary>

**B.** Cancelling needs `abort`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A long computation inside an async task should:

- A) Run as it is
- B) Get an `.await`
- C) Move to `spawn_blocking` or a thread pool
- D) Be wrapped in `async`

<details><summary>Answer</summary>

**C.** Otherwise other tasks wait.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a `watch` channel keep?

- A) All values
- B) The first value
- C) Nothing
- D) Only the latest value

<details><summary>Answer</summary>

**D.** It is for state, not events.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A future returns `Pending` without arranging a wake-up:

- A) May never be polled again
- B) Is polled on a timer
- C) Panics
- D) Does not compile

<details><summary>Answer</summary>

**A.** Waking is its duty.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An `Rc` alive across `.await` inside `tokio::spawn`:

- A) Works
- B) A compile error
- C) A data race
- D) A panic

<details><summary>Answer</summary>

**B.** The future is not `Send`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A `[u8; 1024]` buffer used after `.await`:

- A) Is copied into a `static`
- B) Is freed
- C) Is stored inside the future
- D) Stays on the thread stack

<details><summary>Answer</summary>

**C.** It is part of the machine state.
→ [Expert theory](expert.en.md)

</details>
