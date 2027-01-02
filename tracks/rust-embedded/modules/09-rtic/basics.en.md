---
title: "09 · RTIC: priorities and resources: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: priorities and resources: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-interrupts/basics.en.md), [module 08](../08-embassy/basics.en.md) · **Time:** ~45 min

## What this module is about

The warehouse controller has learned to drive a cooling valve: it must be closed no later than a millisecond after a signal. In Embassy an urgent task waits until an ordinary one reaches an `.await`. By the end of the module the reader can:

- give priorities to tasks;
- divide common and personal data;
- read an error about access without a lock.

## Model: an emergency room

A doctor is bandaging a finger. A seriously ill patient is brought in, and the doctor goes to them at once, while the finger will wait. Another finger would have to queue. The order is decided by severity, not by the time of arrival.

```mermaid
flowchart TB
  T["TIMER0, priority 3<br>measure"] -->|"spawn"| C["check, priority 2"]
  T -->|"spawn"| F["finish, priority 1"]
  C --> S[("shared: limit, alarms")]
  F --> S
  T --> L[("local: timer, tick")]
```

**RTIC** (Real-Time Interrupt-driven Concurrency) builds this right on the interrupts of the processor: the choice is made by the NVIC block, not by a scheduler program.

- A **hardware task** is tied to an interrupt of a device: `binds = TIMER0`.
- A **software task** is an `async fn` started with `spawn`.
- A **resource** is data from `#[shared]` or `#[local]`.

## Preparation

`.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "controller"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
portable-atomic = { version = "1", features = ["critical-section"] }
rtic = { version = "2.4", features = ["thumbv6-backend"] }
rtic-sync = "1.6"
```

`thumbv6-backend` chooses the implementation for Cortex-M0. `portable-atomic` with a critical section is needed because this processor has [no atomic addition](../05-interrupts/expert.en.md).

## Explanation of the program

The code is in the [overview](overview.en.md).

1. `dispatchers = [SWI0, SWI1]` are free interrupts. RTIC calls software tasks through them, one for every priority.
2. `init` runs first, with interrupts closed, and returns the starting values of resources.
3. `measure` is the handler of the timer. The timer and the counter lie in `local`: nobody else sees them, so no lock is needed.
4. `check::spawn(tenths)` puts a task into a queue. As soon as `measure` ends, `check` begins: its priority is higher than that of `finish`.
5. `cx.shared.limit.lock(…)` opens access to a common value while the closure runs.
6. `idle` is not described, so in between the processor sleeps.

In RTIC **a bigger number is more important**, unlike in the NVIC registers.

## A forgotten lock

`src/bin/nolock.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    #[shared]
    struct Shared { alarms: u32 }

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) { (Shared { alarms: 0 }, Local {}) }

    #[task(shared = [alarms], priority = 1)]
    async fn slow(cx: slow::Context) { *cx.shared.alarms += 1; }

    #[task(shared = [alarms], priority = 2)]
    async fn urgent(mut cx: urgent::Context) { cx.shared.alarms.lock(|alarms| *alarms += 1); }
}
```

```bash
cargo build -q --release --bin nolock
```

```text
error[E0614]: type `alarms_that_needs_to_be_locked<'_>` cannot be dereferenced
  --> src/bin/nolock.rs:18:40
   |
18 |     async fn slow(cx: slow::Context) { *cx.shared.alarms += 1; }
   |                                        ^^^^^^^^^^^^^^^^^ can't be dereferenced

For more information about this error, try `rustc --explain E0614`.
error: could not compile `controller` (bin "nolock") due to 1 previous error
```

`slow` wants to change common data directly, though the `urgent` task may interrupt it. The mistake is named right in the type: `alarms_that_needs_to_be_locked`.

And for `urgent`, the most important of the users, the lock does nothing: nobody can interrupt it. The macro knows this and removes the extra instructions.

## When to use

| | RTIC | Embassy | RTOS |
|---|---|---|---|
| who preempts | the processor, by priority | nobody; a second executor | a scheduler |
| stack | one for all | one for all | every thread has its own |
| common data | `lock` with a check | `Mutex`, channels | mutexes on the author's conscience |
| deadlock | impossible | possible | possible |
| drivers with `async` | any compatible ones | the most of its own | in C |

**Fits:** driving a motor, valves, measurements by a schedule. **Does not fit:** a network application with a dozen connections, Embassy is handier there.

## Try it yourself

<details>
<summary>Give `check` priority 1 and `finish` priority 2.</summary>


The order does not change in this example: `finish` is started last. But if both were started at once, `finish` would go first.


</details>

<details>
<summary>Remove `SWI1` from `dispatchers`.</summary>


A build error: there are two software priorities and one free interrupt.


</details>

## Beginner mistakes

- ❌ Long work in a task with a high priority → ✅ leave a mark and `spawn` a less important one.
- ❌ Everything in `shared` → ✅ `local` for data of one task.
- ❌ A dispatcher interrupt is taken by a device → ✅ take those that are not used.
- ❌ The same priority for all → ✅ by deadline: the shorter the deadline, the higher.

## Summary

- A priority decides who interrupts whom.
- `shared` requires `lock`, `local` does not.
- The compiler finds a mistake in access.

**Next:** how to pass data without taking the processor at all, and how long a battery will work, is in [module 10](../10-dma-and-power/overview.en.md).

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Operating systems: scheduling](../../../operating-systems/overview.en.md)

## Sources

- [RTIC book](https://rtic.rs/2/book/en/)
- [RTIC: resources](https://rtic.rs/2/book/en/by-example/resources.html)
- [RTIC: hardware tasks](https://rtic.rs/2/book/en/by-example/hardware_tasks.html)
