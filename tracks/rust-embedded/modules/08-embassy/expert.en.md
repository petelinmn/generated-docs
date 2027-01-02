---
title: "08 · Async and Embassy: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async and Embassy: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A clock of your own

`embassy-time` does not know which timer a chip has. It needs a **time driver**: the current moment in ticks and a promise to wake up. Below it is made on the 16-bit `TIMER0`:

`src/lib.rs`:

```rust
#![no_std]

//! The clock for embassy-time on TIMER0: ticks of one microsecond.

use core::{cell::RefCell, task::Waker};
use critical_section::{CriticalSection, Mutex};
use embassy_time_driver::Driver;
use embassy_time_queue_utils::Queue;
use nrf51_pac::{Interrupt, NVIC, TIMER0, interrupt};

const SLICE: u64 = 50_000; // the counter has 16 bits, 65 ms: wake up at least this often

struct State { base: u64, last: u16, queue: Queue }

struct Clock(Mutex<RefCell<State>>);

embassy_time_driver::time_driver_impl!(static CLOCK: Clock =
    Clock(Mutex::new(RefCell::new(State { base: 0, last: 0, queue: Queue::new() }))));

fn timer() -> &'static nrf51_pac::timer0::RegisterBlock {
    // SAFETY: only this file works with TIMER0, always inside a critical section.
    unsafe { &*TIMER0::ptr() }
}

impl State {
    fn now(&mut self) -> u64 {
        timer().tasks_capture[1].write(|w| unsafe { w.bits(1) });
        let counter = timer().cc[1].read().bits() as u16;
        self.base += u64::from(counter.wrapping_sub(self.last)); // the part added since the last look
        self.last = counter;
        self.base
    }

    /// Wakes those whose time has come and sets the alarm for the next one.
    fn plan(&mut self) {
        loop {
            let now = self.now();
            let next = self.queue.next_expiration(now);
            let wait = next.saturating_sub(now).clamp(20, SLICE);
            timer().cc[0].write(|w| unsafe { w.bits(u32::from(self.last.wrapping_add(wait as u16))) });
            if self.now() - now < wait { return } // the moment is still ahead: the alarm will not be missed
        }
    }
}

impl Driver for Clock {
    fn now(&self) -> u64 {
        critical_section::with(|cs| self.0.borrow_ref_mut(cs).now())
    }

    fn schedule_wake(&self, at: u64, waker: &Waker) {
        critical_section::with(|cs| {
            let mut state = self.0.borrow_ref_mut(cs);
            if state.queue.schedule_wake(at, waker) { state.plan() }
        });
    }
}

#[interrupt]
fn TIMER0() {
    critical_section::with(|cs: CriticalSection| {
        timer().events_compare[0].reset();
        CLOCK.0.borrow_ref_mut(cs).plan();
    });
}

/// Call once, before the first wait.
pub fn start_clock(_timer: TIMER0) {
    timer().prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4
    timer().intenset.write(|w| w.compare0().set());
    timer().tasks_start.write(|w| unsafe { w.bits(1) });
    critical_section::with(|cs| CLOCK.0.borrow_ref_mut(cs).plan());
    // SAFETY: the state is ready, the handler may run.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}
```

- `now` adds a 64-bit time up from pieces: how much was added since the last look. It is right if one looks more often than a full circle of the counter, so the alarm is set no further than 50 ms ahead.
- `Queue` keeps whom to wake up and when. `next_expiration` wakes those whose time has come and returns the next moment.
- In `plan` the time is checked again after setting the alarm. Otherwise a moment that passed during these microseconds would wait for a whole circle of the counter.
- `time_driver_impl!` registers the driver for the whole program. There cannot be a second one: the linker finds two equal names.

In HALs the drivers for nRF and STM32 are built the same way, but on an RTC clock or 32-bit timers: the chip wakes up less often.

## A pool of tasks

`src/bin/pool.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

#[embassy_executor::task(pool_size = 2)]
async fn watch(room: &'static str, pause: u64) {
    loop {
        Timer::after_millis(pause).await;
        hprintln!("{}", room);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    let start = Instant::now();
    spawner.spawn(watch("tea", 40).unwrap());
    spawner.spawn(watch("coffee", 65).unwrap());
    hprintln!("the third: {}", if watch("cocoa", 10).is_err() { "no place" } else { "started" });
    Timer::at(start + embassy_time::Duration::from_millis(100)).await;
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin pool
```

```text
the third: no place
tea
coffee
tea
```

`#[task(pool_size = 2)]` sets aside room for two copies in a `static`. The third one gets an error, not memory from a heap. That is why `spawn` is not a surprise a month later: if there was enough room in a test, there will be enough later.

How much it takes:

```bash
rust-size target/thumbv6m-none-eabi/release/two target/thumbv6m-none-eabi/release/fan
```

```text
   text	   data	    bss	    dec	    hex	filename
  10444	      0	    352	  10796	   2a2c	target/thumbv6m-none-eabi/release/two
  10088	      0	    472	  10560	   2940	target/thumbv6m-none-eabi/release/fan
```

Two programs with an executor, a clock, queues and printing fit into 11 KB of Flash and half a kilobyte of RAM.

## Reference

| Means | Effect |
|---|---|
| `Timer::after`, `Timer::at` | after some time; at a set moment |
| `Ticker::every` | an even rhythm |
| `with_timeout`, `with_deadline` | a limit of waiting |
| `select`, `select3`, `select_array` | the first of the events |
| `join`, `join_array` | all together, in one task |
| `yield_now` | give one turn away |
| `block_on` | wait for one future without an executor |

| Executor | Where it works |
|---|---|
| `thread` | in place of `main`, sleeps with `wfe` |
| `InterruptExecutor` | in an interrupt with a chosen priority |
| `raw::Executor` | a variant of your own: another core, a game loop |

Two executors give preemption: the tasks of `InterruptExecutor` interrupt the tasks of the main one.

## Gotchas

- **Ticks**: the frequency `tick-hz-…` is set once per program, and it must match the time driver.
- **Variables across `.await`** are kept in the task: a 1 KB buffer makes it 1 KB bigger forever.
- **A `Spawner` cannot be passed into an interrupt**: there is `SendSpawner` for that, and the task must be `Send`.
- **`join` is not parallel**: the branches go in turn inside one task.
- **Sleep and a debugger**: the executor puts the processor to sleep, and on some chips the log breaks.
- **Versions** of Embassy crates are updated together: a mismatched `embassy-time-driver` does not link.

## Interview questions

<details>
<summary>How does the executor differ from an RTOS scheduler?</summary>


It does not take the processor away: switching happens only at `.await`.


</details>

<details>
<summary>Where is the state of a task kept?</summary>


In static memory, the size is known when building.


</details>

<details>
<summary>How does the processor fall asleep?</summary>


When there are no ready tasks, the executor runs `wfe`.


</details>

<details>
<summary>Who wakes a task up?</summary>


An interrupt, through a `Waker`.


</details>

<details>
<summary>How does a `Signal` differ from a `Channel`?</summary>


It keeps only the last value.


</details>

<details>
<summary>Why a `Ticker` if there is `Timer::after`?</summary>


It does not pile up lateness.


</details>

<details>
<summary>What happens when a second copy of a task is started without `pool_size`?</summary>


An error: the room is taken.


</details>

<details>
<summary>How to get preemption in Embassy?</summary>


A second executor in an interrupt with a higher priority.


</details>

<details>
<summary>What is dangerous in `with_timeout`?</summary>


The cancelled operation may have been done by half.


</details>

<details>
<summary>Why not Tokio?</summary>


It needs an operating system, a heap and threads.


</details>

## Code review checklist

- There are no blocking delays and empty loops in tasks.
- Every external wait has a limit.
- A `Ticker` keeps the rhythm.
- Operations that are cancelled are safe to cancel.
- Buffers do not live across `.await` without need.
- The end of a task is handled or impossible.

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
- [select and cancellation](../../../rust-async/modules/04-select-and-cancellation/overview.en.md)

## Sources

- [embassy-time-driver](https://docs.rs/embassy-time-driver/latest/embassy_time_driver/)
- [embassy-time-queue-utils](https://docs.rs/embassy-time-queue-utils/latest/embassy_time_queue_utils/)
- [embassy-nrf](https://docs.embassy.dev/embassy-nrf/)
- [Embassy: examples](https://github.com/embassy-rs/embassy/tree/main/examples)
