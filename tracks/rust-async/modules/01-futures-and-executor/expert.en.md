---
title: "01 · Futures and the executor: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# 01 · Futures and the executor: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## The poll contract

| Rule | What happens if broken |
|---|---|
| do not block the thread | the other tasks of the thread stand still |
| having returned `Pending`, ensure a `wake` | the task hangs |
| keep the last `Waker` passed in | the wake-up goes to the wrong task |
| do not poll again after `Ready` | unspecified by the trait contract: a panic, a hang; not a memory safety violation |
| spurious wake-ups are allowed | `poll` must re-check readiness |

## Gotchas

- `Future` does not guarantee exactly one `poll` per `wake`.
- A variable with a destructor declared before an `await` lives to the end of its scope and gets into the future even if no longer used.
- A `std::sync::MutexGuard` across `await` makes the future not `Send`.
- A recursive `async fn` needs boxing: `Box::pin`.
- A dropped future simply stops running at its current `await`.

## Interview questions

<details>
<summary>What does calling an `async fn` do?</summary>


Creates a future; the body does not run.


</details>

<details>
<summary>What to return from `poll` if there is no result?</summary>


`Pending`, after saving the `Waker`.


</details>

<details>
<summary>Why a `Waker`?</summary>


So the executor does not poll everyone continuously.


</details>

<details>
<summary>Does the standard library have an executor?</summary>


No.


</details>

<details>
<summary>What does an `async fn` compile into?</summary>


A state machine.


</details>

<details>
<summary>What determines the size of a future?</summary>


The data surviving an `await`.


</details>

<details>
<summary>Why `Pin`?</summary>


A future may refer to its own fields, so it must not move.


</details>

<details>
<summary>May you poll after `Ready`?</summary>


No.


</details>

<details>
<summary>What is "cooperative multitasking"?</summary>


A task gives up control itself.


</details>

<details>
<summary>How to cancel a future?</summary>


Drop it.


</details>

## Code review checklist

- No blocking calls in `poll`.
- The current `Waker` is saved before `Pending`.
- Large arrays do not live across `await`.
- No lock guard across `await`.
- Every future is awaited or spawned.

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Async and Tokio (Rust)](../../../rust/modules/13-async-and-tokio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Future::poll](https://doc.rust-lang.org/std/future/trait.Future.html#tymethod.poll)
- [std::task::Wake](https://doc.rust-lang.org/std/task/trait.Wake.html)
