---
title: "12 · Designing asynchronous programs: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Designing asynchronous programs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Is async needed at all

| Task | The best choice |
|---|---|
| thousands of connections, mostly waiting | Tokio |
| computations on all cores | `rayon` |
| a utility with a dozen files | threads or sequential code |
| both | Tokio for I/O, `rayon` with `oneshot` for computations |

## Structured concurrency

The rule: a task does not outlive the one who created it. `JoinSet` and `join!` follow it, a lonely `tokio::spawn` does not: its result and panic are lost. So a `JoinHandle` is not silently thrown away. Tokio has no full scope for a borrowing `spawn` (like `std::thread::scope`): a future may be forgotten with `mem::forget`, and the references would become invalid.

## A library and the runtime

A library that calls `tokio::spawn` ties its user to Tokio. Softer: return a future and leave the start to the caller, or accept `AsyncRead + AsyncWrite`. Hiding `block_on` inside a synchronous API is dangerous: from asynchronous code it panics.

## A code review example

The change: "refresh the stock of all shops".

```rust
async fn refresh(state: Arc<Mutex<HashMap<u32, u32>>>, shops: Vec<u32>) {
    let mut stock = state.lock().unwrap();
    for shop in shops {
        let left = fetch(shop).await;
        stock.insert(shop, left);
    }
}
```

Reviewer's comments:

1. **Important.** The lock is held across an `await`: the future is not `Send`, and if run on one thread, readers stand still for the whole round.
2. **Important.** `fetch` without a time limit: one silent shop stops the refresh forever.
3. **Medium.** The requests go one by one although they are independent.

The fix:

```rust
async fn refresh(state: Arc<Mutex<HashMap<u32, u32>>>, shops: Vec<u32>) {
    let fresh: HashMap<u32, u32> = stream::iter(shops)
        .map(|shop| async move {
            let left = timeout(Duration::from_secs(2), fetch(shop)).await;
            left.inspect_err(|_| tracing::warn!(shop, "no answer")).ok().map(|left| (shop, left))
        })
        .buffer_unordered(8)
        .filter_map(std::future::ready)
        .collect()
        .await;
    state.lock().unwrap().extend(fresh);
}
```

The lock is taken for an instant, the requests are parallel and limited, a silent shop keeps its previous value.

## Gotchas

- Two actors asking each other and waiting for the answers deadlock like two locks. The links must go one way.
- A queue limit without a timeout at the sender moves the hang one level up.
- Retries on every level multiply: three on three levels make 27 requests. One level retries.
- Messages in an actor's queue are lost on a panic.
- An actor's `select!` that processes inside a branch does not read the queue meanwhile: long work is started separately, and its result is sent back as a message.

## Interview questions

<details>
<summary>How is an actor better than a mutex?</summary>


Operations with waiting hold no lock, there is a queue and backpressure.


</details>

<details>
<summary>When is an actor not needed?</summary>


For short changes and state that lives in a database.


</details>

<details>
<summary>How does an actor learn that it is time to stop?</summary>


The channel closed: no handles are left.


</details>

<details>
<summary>Why is a quick refusal better than a long queue?</summary>


Otherwise the system spends time on work nobody waits for any more.


</details>

<details>
<summary>What is structured concurrency?</summary>


The lifetime of child tasks is limited by the lifetime of their creator.


</details>

<details>
<summary>What happens to a panic in `spawn`?</summary>


It gets into the `JoinHandle`; if that is thrown away, it is lost.


</details>

<details>
<summary>How not to make a hundred equal requests?</summary>


Coalesce them through `OnceCell` or a cache with this ability.


</details>

<details>
<summary>Why is the core made synchronous?</summary>


It is easier to check and to call from anywhere.


</details>

<details>
<summary>How to combine Tokio and computations?</summary>


Compute in `rayon` or `spawn_blocking`, return the result through `oneshot`.


</details>

<details>
<summary>What is dangerous about retries on several levels?</summary>


Their number multiplies.


</details>

## Code review checklist

- Every task has an owner awaiting its end.
- Queues and groups of tasks have a limit.
- No lock lives across an `await`.
- Rules are separated from I/O.
- Shutdown is covered by a test.

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Design and idioms (Rust)](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Rust: web services](../../../rust-web/overview.en.md)

## Sources

- [Alice Ryhl: actors with Tokio](https://ryhl.io/blog/actors-with-tokio/)
- [Notes on structured concurrency](https://vorpus.org/blog/notes-on-structured-concurrency-or-go-statement-considered-harmful/)
- [AWS: using load shedding to avoid overload](https://aws.amazon.com/builders-library/using-load-shedding-to-avoid-overload/)
