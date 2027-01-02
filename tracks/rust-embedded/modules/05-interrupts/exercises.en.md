---
title: "Exercises: 05 · Interrupts"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Interrupts

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Work once a period

**Task:** write `Every`: `ready(now)` returns `true` once in `period` ticks. The `u32` counter overflows, calls may be late, the rhythm must not drift.

<details>
<summary>Hint</summary>


The difference `now.wrapping_sub(last)` is right after an overflow too.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "every"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

/// Work repeated every `period` ticks of a counter that overflows.
pub struct Every { period: u32, last: u32 }

impl Every {
    pub const fn new(period: u32, now: u32) -> Self { Self { period, last: now } }

    /// `true` once per period. Missed periods are not caught up.
    pub fn ready(&mut self, now: u32) -> bool {
        let passed = now.wrapping_sub(self.last); // right even after the overflow
        if passed < self.period { return false }
        self.last = now.wrapping_sub(passed % self.period); // no slow drift
        true
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn survives_the_overflow_of_the_counter() {
        let start = u32::MAX - 15;
        let mut every = Every::new(10, start);
        let times: Vec<u32> = (0..40).filter(|n| every.ready(start.wrapping_add(*n))).collect();
        assert_eq!(times, [10, 20, 30]);
    }

    #[test]
    fn a_late_call_does_not_shift_the_rhythm() {
        let mut every = Every::new(10, 0);
        assert!(every.ready(37));
        assert!(!every.ready(39));
        assert!(every.ready(40));
    }
}
```

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The comparison `now >= next` would break in 49 days of work. The remainder keeps the rhythm: after a call at 37 the next moment is 40, not 47.


</details>

## 2. Find the mistakes in a handler

**Task:** what is wrong here?

```rust
#[interrupt]
fn UART0() {
    let uart = unsafe { &*UART0::ptr() };
    let byte = uart.rxd.read().rxd().bits();
    hprintln!("got {}", byte);
    while QUEUE.is_full() {}
    critical_section::with(|cs| QUEUE.borrow_ref_mut(cs).push(byte).unwrap());
}
```

<details>
<summary>Hint</summary>


Look for what lasts long and for what is not done.


</details>

<details>
<summary>Solution</summary>

1. The `RXDRDY` event is not cleared: the handler will be called endlessly.
2. `while` waits for room, but only `main` can free it, and `main` stands still.
3. `hprintln!` stops the processor for milliseconds: the next bytes are lost.
4. `unwrap` on a full queue is a panic because of somebody else's data. Count the loss and return.
5. One byte is read: several may have come while waiting, so read in a loop while there are events.

</details>

## 3. Who is right about priorities

**Task:** three handlers: receiving UART (a byte every 87 µs), a button, computing a report (5 ms). Set the priorities and check whether bytes are lost if the UART has a reserve of 6 bytes.

<details>
<summary>Hint</summary>


Compare the longest obstacle with the reserve of the receiver.


</details>

<details>
<summary>Solution</summary>

The reserve of the UART is 6 × 87 ≈ 520 µs. It may not be delayed longer.

- UART is 0, the highest: the work is short, the deadline is hard.
- The button is 1: a person does not notice even 50 ms.
- The report is 3: 5 ms, everybody interrupts it. It is better still to move the report into `main`.

A priority is not enough: critical sections anywhere in the program delay the UART too. The longest of them together with other handlers of the same or a higher level must fit into 520 µs.

</details>
