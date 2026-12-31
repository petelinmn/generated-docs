---
title: "05 · Timeouts and shutdown: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Timeouts and shutdown: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Operating system signals

`Ctrl+C` comes from a person, `SIGTERM` from Docker, Kubernetes and systemd. Both have to be listened for:

```rust
use tokio::signal;

async fn stop_signal() {
    let ctrl_c = async { signal::ctrl_c().await.expect("cannot listen for Ctrl+C") };

    #[cfg(unix)]
    let terminate = async {
        signal::unix::signal(signal::unix::SignalKind::terminate())
            .expect("cannot listen for SIGTERM")
            .recv()
            .await;
    };
    #[cfg(not(unix))]
    let terminate = std::future::pending::<()>();

    tokio::select! {
        _ = ctrl_c => {}
        _ = terminate => {}
    }
}
```

> ⚠️ Verify: the function follows the Tokio documentation, but the reaction to `SIGTERM` was not run in this module: the experiments were made on Windows.

After the first `ctrl_c()` Tokio replaces the default reaction to the signal for good: a second `Ctrl+C` no longer ends the process by itself. It is handy to treat a repeated signal as "exit at once".

## The order of shutdown

1. Stop taking new work: close the listening socket, stop reading the queue.
2. Tell the tasks with a token.
3. Wait for the started work with a time limit.
4. Close what is shared: the database pool, sending of metrics and logs.
5. Exit with a code that tells a clean stop from a forced one.

## Reference

| Tool | Behaviour |
|---|---|
| `timeout(d, f)` | a relative limit; with `Duration::ZERO` the operation is polled once |
| `timeout_at(t, f)` | a limit by a moment in time |
| `token.cancelled()` | cancellation safe, also fires after an earlier `cancel` |
| `token.run_until_cancelled(f)` | `Some(result)` or `None` |
| `token.drop_guard()` | `cancel` when dropped |
| `tracker.close()` and `wait()` | closing does not prevent adding tasks but lets `wait` finish |
| `JoinSet` | aborts its tasks when dropped; `TaskTracker` does not |

## Gotchas

- The Tokio timer has a precision of about a millisecond.
- A `timeout` around `write_all` leaves the connection in an unknown state: it is closed, not used further.
- Nested timeouts: the inner one must be shorter than the outer one, otherwise the outer fires and the error details are lost.
- `spawn_blocking` tasks are not interrupted, and dropping the runtime waits for them. `Runtime::shutdown_timeout` limits that wait.
- A token created inside a reconnect loop is not linked to stopping the program. A `child_token` is needed.

## Interview questions

<details>
<summary>What does `timeout` return?</summary>


A `Result` where `Err(Elapsed)` means the time is up.


</details>

<details>
<summary>What happens to the operation on a timeout?</summary>


Its future is dropped; the remote side may never know.


</details>

<details>
<summary>How is a deadline better than a timeout per step?</summary>


It limits the sum, not each part.


</details>

<details>
<summary>How is a token better than `abort`?</summary>


The task chooses where to stop and cleans up.


</details>

<details>
<summary>Why may `wait` never return?</summary>


The `TaskTracker` is not closed or a task does not listen to the token.


</details>

<details>
<summary>Why limit the shutdown?</summary>


Otherwise the process is killed from outside without cleanup.


</details>

<details>
<summary>Why did `timeout` not interrupt a synchronous function?</summary>


While it runs, nobody polls the timer.


</details>

<details>
<summary>Which signal does Kubernetes send?</summary>


`SIGTERM`, then `SIGKILL` when the grace period ends.


</details>

<details>
<summary>Does cancellation spread from a child token to the parent?</summary>


No.


</details>

<details>
<summary>What is closed last?</summary>


Shared resources: the pool, the log, metrics.


</details>

## Code review checklist

- Every external call has a limit.
- Long loops listen to the token.
- `cancel` is followed by a wait with a limit.
- `SIGTERM` is handled.
- A retry after a timeout is idempotent.

## Related materials

- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [context and synchronization (Go)](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [tokio::signal](https://docs.rs/tokio/1/tokio/signal/index.html)
- [CancellationToken](https://docs.rs/tokio-util/0.7/tokio_util/sync/struct.CancellationToken.html)
- [Runtime::shutdown_timeout](https://docs.rs/tokio/1/tokio/runtime/struct.Runtime.html#method.shutdown_timeout)
