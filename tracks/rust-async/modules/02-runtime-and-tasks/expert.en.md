---
title: "02 · Runtime and tasks: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime and tasks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## How the runtime shares time

- Each worker thread of a multi-threaded runtime has its own queue and may take tasks from others (work stealing).
- A task has a cooperation budget: Tokio resources periodically return `Pending` so an always-ready task does not hold the thread forever.
- A plain computation loop without Tokio resources does not spend the budget; add `yield_now` or move it out.

## Gotchas

- `abort` acts only at an `await`: a computing task continues up to it.
- Already started `spawn_blocking` work cannot be aborted.
- The blocking pool is large but not endless: bound heavy computation yourself.
- When `main` ends, `#[tokio::main]` destroys the runtime and unfinished tasks are dropped.
- `block_on` inside a runtime panics.
- `!Send` tasks are run with `LocalSet` and `spawn_local`.

## Interview questions

<details>
<summary>How does a task differ from a thread?</summary>


It is cheaper and switches cooperatively.


</details>

<details>
<summary>`join!` or `spawn`?</summary>


`join!` is within one task, `spawn` is independent.


</details>

<details>
<summary>What happens on `drop(JoinHandle)`?</summary>


The task continues.


</details>

<details>
<summary>And on `drop(JoinSet)`?</summary>


The tasks are aborted.


</details>

<details>
<summary>Why does `spawn` require `Send`?</summary>


A task may move between threads.


</details>

<details>
<summary>What to do with a blocking call?</summary>


`spawn_blocking`.


</details>

<details>
<summary>What happens to a panic in a task?</summary>


It returns as a `JoinError`.


</details>

<details>
<summary>How to bound concurrency?</summary>


With a semaphore or `buffer_unordered`.


</details>

<details>
<summary>What is work stealing?</summary>


A free thread takes tasks from another's queue.


</details>

<details>
<summary>What happens to tasks after `main`?</summary>


They are dropped with the runtime.


</details>

## Code review checklist

- No blocking calls in async code.
- A `JoinHandle` is awaited or the detaching is deliberate.
- The number of concurrent tasks is bounded.
- Long loops yield control.
- No work is lost on leaving `main`.

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [Cooperative task scheduling](https://docs.rs/tokio/1/tokio/task/coop/)
- [LocalSet](https://docs.rs/tokio/1/tokio/task/struct.LocalSet.html)
- [spawn_blocking](https://docs.rs/tokio/1/tokio/task/fn.spawn_blocking.html)
