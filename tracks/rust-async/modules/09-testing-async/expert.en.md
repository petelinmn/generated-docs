---
title: "09 · Testing asynchronous code: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Testing asynchronous code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Polling step by step

`tokio_test::task::spawn` lets you call `poll` by hand and see whether the task was woken. No runtime is needed, the order of events is fully set:

```rust
use tokio::sync::Semaphore;

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;
    use tokio_test::{assert_pending, assert_ready_ok, task};

    #[test]
    fn a_waiter_wakes_when_a_table_is_free() {
        let tables = Semaphore::new(1);
        let guest = tables.try_acquire().unwrap();

        let mut next = task::spawn(tables.acquire());
        assert_pending!(next.poll());

        drop(guest);
        assert!(next.is_woken());
        let _table = assert_ready_ok!(next.poll());
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

This is how your own `Future`s and synchronization primitives are checked: a lost wake-up is seen at once by `is_woken`.

## Attribute parameters

| Parameter | Meaning |
|---|---|
| `flavor = "current_thread"` | the default, one thread |
| `flavor = "multi_thread", worker_threads = 4` | real parallelism |
| `start_paused = true` | a paused clock, single-threaded only |

`time::advance(d)` moves the clock by hand; the automatic jump does not happen while `spawn_blocking` is running.

## Races

A test on several threads catches a race by chance. The `loom` crate goes through possible interleavings of threads for code written on its replacements of `std::sync`. Authors of primitives need it; channels and mutexes are enough for application code.

> ⚠️ Verify: `loom` is described from the documentation and was not run in this module.

## Gotchas

- On a paused clock two timers with the same deadline fire in one jump, and the order of tasks between them is not promised.
- `reqwest` and real sockets with paused time give false timeouts: the network has not answered yet, and the clock has already jumped. Such tests run on an ordinary clock.
- A `static` or `OnceCell` with a Tokio client breaks: the runtime of the first test is already gone, and the client is tied to it.
- A single-threaded runtime hides `Send` mistakes but not database races: those need `multi_thread`.
- `cargo test` runs tests in parallel; shared ports, files and environment variables disturb each other.

## Interview questions

<details>
<summary>What does `#[tokio::test]` do?</summary>


Creates a runtime and runs the test body on it.


</details>

<details>
<summary>How to check an hour-long timeout quickly?</summary>


With paused time: `start_paused = true`.


</details>

<details>
<summary>Why must code use `tokio::time::Instant`?</summary>


It follows the Tokio clock, the standard one does not.


</details>

<details>
<summary>Does a test notice a panic in `spawn`?</summary>


Only if the `JoinHandle` is awaited.


</details>

<details>
<summary>What is bad about `sleep` in tests?</summary>


It is slow and unreliable on a loaded machine.


</details>

<details>
<summary>How to check a network protocol without a network?</summary>


Make the code generic over `AsyncRead + AsyncWrite` and substitute `duplex` or `tokio_test::io`.


</details>

<details>
<summary>How to reproduce a particular interleaving?</summary>


Poll futures by hand through `tokio_test::task`.


</details>

<details>
<summary>What is `loom` for?</summary>


To go through thread interleavings in synchronization code.


</details>

<details>
<summary>Why does paused time get in the way of a real network?</summary>


The clock jumps to the timeout while the answer is still on its way.


</details>

<details>
<summary>How to check cancellation safety?</summary>


Poll, drop, make sure the data is not lost.


</details>

## Code review checklist

- No `sleep` for synchronization.
- All tasks of the test are finished or aborted.
- Time is measured by the Tokio clock.
- Every test has its own ports and files.
- An error, a timeout and a stop are all checked.

## Related materials

- [Async in traits and closures](../08-async-traits-and-closures/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [tokio::test](https://docs.rs/tokio/1/tokio/attr.test.html)
- [tokio_test::task](https://docs.rs/tokio-test/0.4/tokio_test/task/index.html)
- [loom](https://docs.rs/loom/latest/loom/)
