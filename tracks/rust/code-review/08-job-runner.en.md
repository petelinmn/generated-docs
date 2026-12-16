---
title: "08 · Running jobs in threads"
lang: en
track: rust
kind: code-review
doc: task
slug: 08-job-runner
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 08 · Running jobs in threads 🟡

🌐 [Русский](08-job-runner.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A function processes jobs with `work` in several threads. Requirements:

- Results come in job order.
- No more than `workers` threads (at least one).
- A panic in `work` becomes an `Err` instead of silently losing a result.
- The function always returns.

## Code

`job_runner.rs`:

```rust
use std::sync::mpsc;
use std::thread;

pub fn run(jobs: Vec<u64>, workers: usize, work: fn(u64) -> u64) -> Result<Vec<u64>, String> {
    let (sender, receiver) = mpsc::channel();
    for job in jobs {
        let sender = sender.clone();
        thread::spawn(move || {
            sender.send(work(job)).unwrap();
        });
    }
    Ok(receiver.iter().collect())
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · blocker · the original `sender` is never dropped**

`receiver.iter()` ends only when **all** senders are dropped. The clones go to the threads while the original lives until the function ends: it always hangs. Add `drop(sender)` before reading, or use scoped threads.

**PR comment:** "Blocker: the function never returns"

</details>

<details><summary>Problem 2</summary>

**Line 6 · important · a thread per job**

The `workers` parameter is unused: a thousand jobs mean a thousand threads. Spawn a fixed number of threads that take jobs by index.

**PR comment:** "`workers` is ignored"

</details>

<details><summary>Problem 3</summary>

**Line 9 · blocker · the order is random and a panic is lost**

Results arrive as they finish, not in job order. If `work` panics, the thread dies, the result is simply missing and `Ok` is still returned. Carry the index and check `join`.

**PR comment:** "Blocker: carry the index and `join`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** Cloning the sender for each thread is the right technique: the channel is multi-producer. The problem is the original, not the clones.

</details>

<details><summary>Comments that do not count</summary>

`jobs: Vec<u64>` takes ownership needlessly: `&[u64]` would do. Projects usually take the `rayon` crate for this kind of parallelism.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/job_runner.rs](code/src/fixed/job_runner.rs), [code/tests/job_runner.rs](code/tests/job_runner.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test job_runner
```

</details>

<details><summary>Related materials</summary>

- [12 · Concurrency](../modules/12-concurrency/overview.en.md)

</details>

<details><summary>Sources</summary>

- [std::sync::mpsc](https://doc.rust-lang.org/std/sync/mpsc/index.html)
- [std::thread::scope](https://doc.rust-lang.org/std/thread/fn.scope.html)

</details>
