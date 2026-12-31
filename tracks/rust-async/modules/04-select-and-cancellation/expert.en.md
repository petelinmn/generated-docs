---
title: "04 · select! and cancellation: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! and cancellation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## What may be dropped

The property is stated in the docs of each method, in the "Cancel safety" section.

| Operation | Safe | What is lost |
|---|---|---|
| `mpsc::Receiver::recv` | yes | nothing |
| `mpsc::Sender::send` | no | the message; the replacement is `reserve` |
| `TcpListener::accept` | yes | nothing |
| `AsyncReadExt::read` | yes | nothing |
| `AsyncReadExt::read_exact`, `read_to_end` | no | the part already read |
| `AsyncWriteExt::write_all` | no | unknown how much was written |
| `Mutex::lock`, `Semaphore::acquire` | no | the place in the queue |
| `sleep`, `interval.tick` | yes | nothing |

For `lock` and `acquire` no data disappears, but the wait starts over.

## Ways to protect work

1. Move the work into `tokio::spawn` and wait for the `JoinHandle`: the wait is dropped, not the work.
2. Keep the state in a struct, not in the future's local variables.
3. Split the operation into a safe wait and a short synchronous step: `reserve().await`, then `send`.
4. Make the operation repeatable: a write by an idempotency key.

## How cancellation works inside

The compiler turns an `async fn` into a state machine, and local variables living across an `await` become its fields. Dropping the machine calls `Drop` for the fields of the current state. Hence the limits:

- `Drop` is synchronous: no `await` in it, so async cleanup (send `ROLLBACK`, close a connection politely) needs a separate task;
- a task that never reaches an `await` is not cancelled;
- `spawn_blocking` cannot be stopped: a synchronous function runs to the end.

## Gotchas

- A future may be cancelled without `select!`: `timeout`, `JoinHandle::abort`, a client disconnect in hyper, `try_join!` on the first error.
- A panic in a branch body happens after the other branches were dropped.
- An `interval` for a branch is created before the loop. Created inside, it fires at once on every step.
- A `sleep` in a loop branch counts anew on each step: it is an idle timer, not an overall deadline.

## Interview questions

<details>
<summary>What happens to the branches not chosen?</summary>


Their futures are dropped, execution stops at the last `await`.


</details>

<details>
<summary>How does `select!` differ from `join!`?</summary>


The former takes one result and drops the rest, the latter waits for all.


</details>

<details>
<summary>Do the branches run in parallel on different cores?</summary>


No, in one task, in turn.


</details>

<details>
<summary>What is cancellation safety?</summary>


Being able to drop an operation at an `await` without losing data.


</details>

<details>
<summary>Is `read_exact` safe?</summary>


No: the part already read is lost.


</details>

<details>
<summary>How not to lose a message in `send` inside `select!`?</summary>


Wait for `reserve` and send through the permit received.


</details>

<details>
<summary>What is `biased` for?</summary>


To set the priority of branches.


</details>

<details>
<summary>Why is `tokio::pin!` needed?</summary>


To poll the same future by reference on different loop steps.


</details>

<details>
<summary>Can `Drop` contain an `await`?</summary>


No. Cleanup is handed to a separate task.


</details>

<details>
<summary>Does dropping a `JoinHandle` stop the task?</summary>


No, `abort` does that.


</details>

## Code review checklist

- Loop branches contain only cancellation safe operations.
- Collected data is kept outside the branches.
- Timers are created before the loop.
- With `biased` the frequent source goes last.
- Closing of every channel is handled.

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [select!: cancellation safety](https://docs.rs/tokio/1/tokio/macro.select.html#cancellation-safety)
- [mpsc::Sender::reserve](https://docs.rs/tokio/1/tokio/sync/mpsc/struct.Sender.html#method.reserve)
- [JoinHandle](https://docs.rs/tokio/1/tokio/task/struct.JoinHandle.html)
