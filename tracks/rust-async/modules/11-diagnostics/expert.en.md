---
title: "11 · Diagnostics and performance: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Diagnostics and performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## The poll budget

A task whose channel always has data would never get `Pending` and never yield the thread. Tokio gives each a **cooperative budget**: after a certain number of operations Tokio resources return `Pending` by themselves. The budget does not help pure computations: put `yield_now().await` there or move the work out.

A guideline of the Tokio authors: no more than 10–100 microseconds should pass between two `await`s.

## Tuning the runtime

| Parameter | Default | When to change |
|---|---|---|
| `worker_threads` | the number of cores | a container with a processor limit |
| `max_blocking_threads` | 512 | much `spawn_blocking` |
| `thread_keep_alive` | 10 s | rare bursts of blocking work |
| `global_queue_interval` | chosen by itself | a delay of new tasks |

`TOKIO_WORKER_THREADS` changes the number of threads without a rebuild.

## Profiling

- A debug build is tens of times slower: measure only `--release` with `debug = "line-tables-only"`.
- On a flamegraph asynchronous functions are seen as `{{closure}}` inside `poll`; the stack depth reflects the nesting of `await`s.
- A processor profiler does not show **waiting** time: spans are needed for that.
- Frequent small `spawn`s cost an allocation and a wake-up; merge them with `join!` or [`buffer_unordered`](../06-streams/overview.en.md).

## Gotchas

- `block_on` inside asynchronous code panics: "Cannot start a runtime from within a runtime".
- `block_in_place` works only on a multithreaded runtime and stops the neighbouring branches of the same task.
- DNS in `TcpStream::connect("host:80")` goes through `getaddrinfo` in the blocking pool: slow DNS occupies it.
- A forgotten `await` on `tx.send(…)` is a compiler warning, not an error: turn on `#![deny(unused_must_use)]`.
- `RUST_LOG` at the `trace` level may itself be a bottleneck; filter by targets.

## Interview questions

<details>
<summary>How to tell that the runtime is blocked?</summary>


Timers are late, and the busy metric of one thread stays at the maximum.


</details>

<details>
<summary>How long may one work without an `await`?</summary>


A guideline is up to 100 microseconds.


</details>

<details>
<summary>Why does a thread stack not help to find a stuck task?</summary>


A waiting task is a structure on the heap, it is not on the stack.


</details>

<details>
<summary>What does the cooperative budget do?</summary>


Makes a task yield after many ready Tokio operations.


</details>

<details>
<summary>What is dangerous about `span.enter()` in `async`?</summary>


The span stays open during the wait and catches foreign records.


</details>

<details>
<summary>How to avoid a deadlock?</summary>


One order of locks or one owner.


</details>

<details>
<summary>What does a growing number of live tasks show?</summary>


A leak of tasks or a missing limit.


</details>

<details>
<summary>Where to take the waiting time from?</summary>


From spans, not from a processor profile.


</details>

<details>
<summary>Why reduce `worker_threads` in a container?</summary>


So that the number of threads matches the cores given.


</details>

<details>
<summary>What to do with a 50 ms computation?</summary>


`spawn_blocking` or a pool like `rayon`.


</details>

## Code review checklist

- No `std::thread::sleep`, `std::fs` or synchronous clients in asynchronous code.
- Every external wait has a limit.
- Secrets are excluded from `#[instrument]`.
- Locks are taken in one order.
- The number of tasks and the queue lengths are limited and measured.

## Related materials

- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Alice Ryhl: what is blocking](https://ryhl.io/blog/async-what-is-blocking/)
- [tokio::task::coop](https://docs.rs/tokio/1/tokio/task/coop/index.html)
- [runtime::Builder](https://docs.rs/tokio/1/tokio/runtime/struct.Builder.html)
