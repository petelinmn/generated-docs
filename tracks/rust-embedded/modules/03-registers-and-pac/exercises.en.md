---
title: "Exercises: 03 · Registers and PAC"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Registers and PAC

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Random numbers

**Task:** write a driver of the `RNG` random number generator: a byte, a number from zero to a limit without a tilt, a stop in `Drop`.

<details>
<summary>Hint</summary>


The remainder of 256 divided by 6 is not zero: extra bytes must be thrown away.


</details>

<details>
<summary>Solution</summary>


`src/bin/ex1.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Peripherals, RNG};
use panic_semihosting as _;

/// Random numbers from noise of the chip.
struct Random(RNG);

impl Random {
    fn new(rng: RNG) -> Self {
        rng.config.write(|w| w.dercen().enabled()); // even out zeros and ones
        // SAFETY: a one starts the task.
        rng.tasks_start.write(|w| unsafe { w.bits(1) });
        Self(rng)
    }

    fn byte(&mut self) -> u8 {
        while self.0.events_valrdy.read().bits() == 0 {}
        self.0.events_valrdy.reset();
        self.0.value.read().value().bits()
    }

    /// Without a tilt towards small numbers: an unsuitable byte is thrown away.
    fn below(&mut self, limit: u8) -> u8 {
        let fair = u8::MAX - u8::MAX % limit;
        loop {
            let byte = self.byte();
            if byte < fair { return byte % limit }
        }
    }
}

impl Drop for Random {
    // SAFETY: a one starts the task "stop".
    fn drop(&mut self) { self.0.tasks_stop.write(|w| unsafe { w.bits(1) }) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut random = Random::new(Peripherals::take().unwrap().RNG);
    let mut counts = [0_u32; 6];
    for _ in 0..600 { counts[usize::from(random.below(6))] += 1 }
    hprintln!("all sides come up: {}", counts.iter().all(|n| (50..170).contains(n)));
    hprintln!("sum: {}", counts.iter().sum::<u32>());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin ex1
```

```text
all sides come up: true
sum: 600
```

`byte % 6` without throwing away would give 0–3 more often: 256 is not divisible by 6. The generator stops by itself when the driver is no longer needed and does not waste energy.


</details>

## 2. Find the mistakes

**Task:** what is wrong?

```rust
const CTRL: *mut u32 = 0x4000_2500 as *mut u32;

fn enable() {
    unsafe {
        *CTRL |= 4;
        while *CTRL & 8 == 0 {}
    }
}
```

<details>
<summary>Hint</summary>


What does the compiler have the right to do with the loop?


</details>

<details>
<summary>Solution</summary>

1. The accesses are not volatile. The compiler reads `*CTRL` once and turns `while` into an endless loop or removes it.
2. `|=` is a read and a write: an interrupt between them loses a change.
3. Waiting without a limit: at a fault the program hangs.
4. There is no `SAFETY` and no reference to the manual, the numbers 4 and 8 have no names.

```rust
const ENABLE: u32 = 1 << 2;
const READY: u32 = 1 << 3;

fn enable() -> Result<(), Timeout> {
    critical_section::with(|_| {
        // SAFETY: CTRL is a register of this chip, see the manual, 12.3.
        unsafe { CTRL.write_volatile(CTRL.read_volatile() | ENABLE) }
    });
    for _ in 0..10_000 {
        // SAFETY: the same.
        if unsafe { CTRL.read_volatile() } & READY != 0 { return Ok(()) }
    }
    Err(Timeout)
}
```

</details>

## 3. Choose the level

**Task:** a HAL has a timer driver but no mode for capturing an external signal. How to add it without giving the HAL up?

<details>
<summary>Hint</summary>


Most HAL drivers have a way to return the device.


</details>

<details>
<summary>Solution</summary>

1. Check whether the feature is in a newer version of the HAL or in the list of issues of the project.
2. Write a small driver that owns `TIMER1` from the PAC while the HAL uses `TIMER0`.
3. If the same timer is needed, take it from the HAL with a method like `free()`, not through `steal()`.
4. Offer the change to the HAL: the `unsafe` will live and be checked in one place.

</details>
