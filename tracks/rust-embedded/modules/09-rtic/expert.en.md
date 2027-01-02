---
title: "09 · RTIC: priorities and resources: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: priorities and resources: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## The priority ceiling

Every common resource has a **ceiling**: the highest priority among the tasks that use it. The macro computes it when building. `lock` raises the current task to the ceiling, and none of the users of the resource can interrupt it. If the ceiling equals the highest level of Cortex-M0, the fourth, `lock` turns into an ordinary critical section.

| Task | Priority | Uses |
|---|---|---|
| A | 1 | x |
| B | 2 | x, y |
| C | 3 | y |

The ceiling of `x` is 2, the ceiling of `y` is 3. A trace: A holds `x`, signals for C and B come.

| Step | What happens | Works |
|---|---|---|
| 1 | A takes `x`, its priority becomes 2 | A |
| 2 | a signal for C, 3 > 2 | C |
| 3 | C has finished, a signal for B, 2 is not greater than 2 | A |
| 4 | A releases `x`, the priority is 1 again | B |
| 5 | B has finished | A |

Three properties follow:

- **No deadlock.** If task B has begun, all resources it needs are free: otherwise it would not have begun.
- **The delay is limited.** An important task waits for no more than one lock of somebody else.
- **One stack.** An interrupted task goes on only after the one that interrupted it, like a nested call.

This trick is called the **Stack Resource Policy**. It explains why a lock in RTIC costs several instructions.

## Reference

| Notation | Meaning |
|---|---|
| `binds = UART0` | a hardware task |
| `priority = 1…` | bigger is more important; 0 is only `idle` |
| `shared = [a, &b]` | `&b` is read only, without `lock` |
| `local = [x, n: u32 = 0]` | a resource from `init`; a variable of its own with a starting value |
| `#[lock_free]` | common for tasks of one priority, without `lock` |
| `task::spawn(args)` | start, `Err` means busy |
| `rtic::pend(Interrupt::X)` | call an interrupt from the program |
| `(a, b).lock(\|a, b\| …)` | several resources at once |

| A crate nearby | What for |
|---|---|
| `rtic-monotonics` | a clock: `Mono::delay(…).await` |
| `rtic-sync` | channels, an `Arbiter` for a bus, a signal |

| Backend | Processors |
|---|---|
| `thumbv6-backend` | Cortex-M0, M0+ |
| `thumbv7-backend` | Cortex-M3, M4, M7 |
| `thumbv8base-backend`, `thumbv8main-backend` | Cortex-M23, M33 |

## Will it be in time

The check is simple: the worst time of a task consists of three parts.

1. Its own work.
2. The longest lock of a less important task on a resource whose ceiling is not below its priority.
3. All runs of more important tasks during this time.

The valve: 50 µs of work, 20 µs of somebody else's lock, UART for 5 µs every 87 µs. It makes 50 + 20 + 5 = 75 µs with a limit of 1 ms. There is a reserve.

## Gotchas

- **`lock` is not for `.await`**: a resource cannot be held across a wait, the compiler does not allow it. An `Arbiter` is taken for a bus.
- **A panic stops everybody** regardless of priority.
- **A critical section** from somebody else's library closes interrupts completely, and the calculation of deadlines breaks.
- **The number of levels** is limited by the processor: four on Cortex-M0, 16 on many Cortex-M4.
- **Tasks of one priority** do not interrupt each other: a long one holds its neighbours up.
- **One copy of a task**: a loss of an event at a busy `spawn` is seen only in `Err`.

## Interview questions

<details>
<summary>How does RTIC differ from an RTOS?</summary>


The scheduler is the interrupt controller itself, there is one stack, the set of tasks is known when building.


</details>

<details>
<summary>What is a priority ceiling?</summary>


The highest priority among the users of a resource.


</details>

<details>
<summary>Why is a deadlock impossible?</summary>


A task begins only when all its resources are free.


</details>

<details>
<summary>What are `dispatchers` for?</summary>


Software tasks need interrupts through which the processor calls them.


</details>

<details>
<summary>How is `local` better than `shared`?</summary>


It requires no locks.


</details>

<details>
<summary>What does `spawn` of a busy task return?</summary>


`Err` with the passed value.


</details>

<details>
<summary>What is priority inversion?</summary>


An important task waits for an unimportant one that was preempted by a middle one. A priority ceiling rules it out.


</details>

<details>
<summary>RTIC or Embassy?</summary>


RTIC when deadlines matter, Embassy when there is much waiting and ready drivers are needed. They can be combined.


</details>

<details>
<summary>How to assign priorities?</summary>


The shorter the deadline, the higher.


</details>

<details>
<summary>Why is `lock` free for the most important task?</summary>


Nobody can interrupt it, there is no need to raise the priority.


</details>

## Code review checklist

- Priorities are assigned by deadlines, and the deadlines are written down.
- Under a `lock` there are only reading and writing.
- `Err` from `spawn` is handled.
- Data of one task are in `local`.
- There is no long work in hardware tasks.
- Critical sections of others are included in the calculation.

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Operating systems: scheduling](../../../operating-systems/overview.en.md)

## Sources

- [RTIC: internals](https://rtic.rs/2/book/en/internals.html)
- [RTIC: target architectures](https://rtic.rs/2/book/en/internals/targets.html)
- [rtic-monotonics](https://docs.rs/rtic-monotonics/latest/rtic_monotonics/)
- [RTIC and Embassy](https://rtic.rs/2/book/en/rtic_and_embassy.html)
