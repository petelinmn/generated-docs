---
title: "03 · Channels and synchronization: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Channels and synchronization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Channel properties

| Channel | Senders | Receivers | Buffer | A lagging one |
|---|---|---|---|---|
| `mpsc` | many | one | bounded or not | the sender waits |
| `oneshot` | one | one | one value | — |
| `broadcast` | many | many | a ring | loses old ones |
| `watch` | one or several | many | the latest value | skips intermediate ones |

Other tools: `Semaphore`, `Notify`, `RwLock`, `Barrier`, `OnceCell`.

## Gotchas

- A capacity of `mpsc::channel(0)` panics.
- A cycle of bounded channels between tasks can deadlock.
- Awaiting an answer while holding a lock the answerer needs is a deadlock too.
- `watch::Receiver::borrow` holds an internal read lock: do not keep the reference across an `await`.
- The standard library `Mutex` is poisoned after a holder panics; `tokio::sync::Mutex` is not.
- Queued messages are lost if the receiver is dropped.

## Interview questions

<details>
<summary>What is backpressure?</summary>


Slowing senders down when the receiver cannot keep up.


</details>

<details>
<summary>When does `recv` return `None`?</summary>


When all senders are dropped and the queue is empty.


</details>

<details>
<summary>How does `broadcast` differ from `watch`?</summary>


The first delivers values in turn, the second only the latest.


</details>

<details>
<summary>What is `oneshot` for?</summary>


One answer.


</details>

<details>
<summary>When is an async mutex needed?</summary>


When the lock is held across an `await`.


</details>

<details>
<summary>What is an actor?</summary>


A task solely owning state.


</details>

<details>
<summary>How to finish an actor?</summary>


Drop all senders.


</details>

<details>
<summary>Why is an unbounded channel dangerous?</summary>


Memory grows without limit.


</details>

<details>
<summary>What is mutex poisoning?</summary>


A mark that a holder panicked.


</details>

<details>
<summary>Is message order guaranteed?</summary>


Within one sender.


</details>

## Code review checklist

- Channels are bounded, the capacity is justified.
- There is a way for the receiver to finish.
- Locks are not held across `await` needlessly.
- No waiting cycles between tasks.
- `Lagged` and closing are handled.

## Related materials

- [Runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)
- [Goroutines and channels (Go)](../../../golang/modules/09-goroutines-and-channels/overview.en.md)

## Sources

- [tokio::sync](https://docs.rs/tokio/1/tokio/sync/)
- [Shared state](https://tokio.rs/tokio/tutorial/shared-state)
