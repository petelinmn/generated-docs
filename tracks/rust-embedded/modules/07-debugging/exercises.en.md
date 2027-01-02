---
title: "Exercises: 07 · Debugging: defmt, GDB, HardFault"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Debugging: defmt, GDB, HardFault

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The last events

**Task:** before a crash the end of the log matters. Write a ring of the last N events: adding, walking from old to new, the number of lost ones.

<details>
<summary>Hint</summary>


Keep the total number of added ones: the place is the remainder of a division.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "ring-log"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

/// The last N events. Old ones are overwritten: the end matters before a crash.
pub struct RingLog<T, const N: usize> { items: [Option<T>; N], total: usize }

impl<T: Copy, const N: usize> RingLog<T, N> {
    pub const fn new() -> Self { Self { items: [None; N], total: 0 } }

    pub fn push(&mut self, item: T) {
        self.items[self.total % N] = Some(item);
        self.total += 1;
    }

    /// From the oldest to the newest.
    pub fn iter(&self) -> impl Iterator<Item = T> + '_ {
        (self.total.saturating_sub(N)..self.total).filter_map(|n| self.items[n % N])
    }

    pub fn lost(&self) -> usize { self.total.saturating_sub(N) }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn keeps_the_end() {
        let mut log = RingLog::<_, 3>::new();
        assert_eq!(log.iter().count(), 0);
        for n in 1..=5 { log.push(n) }
        assert!(log.iter().eq([3, 4, 5]));
        assert_eq!(log.lost(), 2);
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Put such a ring into `.uninit` next to the text of a panic, and the record of a crash will tell what came before it.


</details>

## 2. Find the cause of a crash

**Task:** a board sent: `HardFault: pc 0x1a4, lr 0x3f1, r0 0x20000105`. At the address `0x1a4` there is the instruction `ldr r0, [r0]`. The processor is Cortex-M0. What happened?

<details>
<summary>Hint</summary>


Look at the last digit of the address.


</details>

<details>
<summary>Solution</summary>

`ldr` reads a word of 4 bytes, and the address `0x20000105` is not divisible by 4. Cortex-M0 cannot do an unaligned read.

In Rust this happens only from `unsafe`: a pointer to bytes was cast to `*const u32`. The fix is `read_unaligned()` or `u32::from_le_bytes`. `addr2line` for `0x3f0` gives the place of the call.

</details>

## 3. A watchdog for three tasks

**Task:** a program polls a sensor once a second, answers over UART and drives a fan. The watchdog has 8 seconds. How to feed it so that hanging of any task causes a restart?

<details>
<summary>Hint</summary>


Every task leaves a mark.


</details>

<details>
<summary>Solution</summary>

1. Every task has its own "alive" flag, which it sets after useful work, not just when called.
2. Once a second the main loop checks whether less than the limit has passed for every task (the sensor 3 s, the fan 2 s). UART may lawfully be silent, its mark is "the receiving loop has passed".
3. All are alive: feed. Otherwise write the name of the stuck task into the black box and wait for a restart.

It may not be fed from an interrupt: it works even when everything else stands still. The timer is turned on at the very beginning of `main`, so that it catches hanging at the start too.

</details>
