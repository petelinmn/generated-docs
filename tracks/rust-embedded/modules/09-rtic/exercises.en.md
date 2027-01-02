---
title: "Exercises: 09 · RTIC: priorities and resources"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · RTIC: priorities and resources

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A button and a lamp

**Task:** a button interrupt toggles a lamp. The handler must be short, the toggling itself is in a less important task, and `idle` prints the state.

<details>
<summary>Hint</summary>


`binds = GPIOTE`, only `spawn` inside.


</details>

<details>
<summary>Solution</summary>


`src/bin/buttons.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::Interrupt;

    #[shared]
    struct Shared { on: bool }

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) { (Shared { on: false }, Local {}) }

    #[idle(shared = [on])]
    fn idle(mut cx: idle::Context) -> ! {
        for press in 1..=3 {
            rtic::pend(Interrupt::GPIOTE); // in place of a finger
            hprintln!("press {}: lamp {}", press, if cx.shared.on.lock(|on| *on) { "on" } else { "off" });
        }
        debug::exit(debug::EXIT_SUCCESS);
        loop { cortex_m::asm::wfi() }
    }

    #[task(binds = GPIOTE, priority = 2)]
    fn button(_: button::Context) { toggle::spawn().ok(); } // already waiting: one toggle is enough

    #[task(shared = [on], priority = 1)]
    async fn toggle(mut cx: toggle::Context) { cx.shared.on.lock(|on| *on = !*on); }
}
```

```bash
cargo run -q --release --bin buttons
```

```text
press 1: lamp on
press 2: lamp off
press 3: lamp on
```

`idle` sees the result right after `pend`: both tasks are more important and manage to run before the next line. `.ok()` on `spawn` fits here: if a toggle is already waiting, a second one at the same moment is a bounce.


</details>

## 2. Assign priorities

**Task:** there are four tasks. Set the priorities for Cortex-M0 and find the worst delay of the valve. The valve and the report share a resource, the lock in the report is 30 µs.

| Task | Deadline | Work |
|---|---|---|
| valve | 1 ms | 50 µs |
| UART, every 87 µs | 500 µs | 5 µs |
| driving the fan | 100 ms | 2 ms |
| report | 10 s | 40 ms |

<details>
<summary>Hint</summary>


The shorter the deadline, the higher.


</details>

<details>
<summary>Solution</summary>

UART is 4, the valve is 3, the fan is 2, the report is 1.

The valve waits for the lock of the report, 30 µs, and works for 50 µs. During these 80 µs the UART runs once or twice: 80 + 10 = 90 µs. It is far from the deadline of 1 ms.

Without a common resource the lock of the report would not influence the valve at all. The fan and the report do not get in the way of the valve: they are less important.

</details>

## 3. Priority inversion

**Task:** in a program with ordinary mutexes an unimportant task L holds a bus, an important one H waits for the bus, and a middle one M computes for 50 ms. How long does H wait? What changes with a priority ceiling?

<details>
<summary>Hint</summary>


Who can work now?


</details>

<details>
<summary>Solution</summary>

With an ordinary mutex: H waits for L, but L is preempted by M. H gets the bus in 50 ms and the rest of the work of L: the middle task held the important one up though it does not use the bus. This happened to the Pathfinder Mars mission in 1997.

With a ceiling: L, having taken the bus, gets the priority of H. M cannot interrupt it. H waits only for the end of the lock of L.

In RTIC this behaviour is the only possible one; in an RTOS it must be turned on for every mutex.

</details>
