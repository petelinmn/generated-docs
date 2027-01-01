---
title: "Exercises: 01 · A program without an operating system"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · A program without an operating system

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The average of the last readings

**Task:** keep the last N readings of a sensor without a heap and without shifting an array, return the average or "no data yet".

<details>
<summary>Hint</summary>


A ring: the number of the next place and the count of filled ones.


</details>

<details>
<summary>Solution</summary>


`src/bin/ex1.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

/// The last N readings; no heap, no shifting.
struct Window<const N: usize> { values: [i16; N], next: usize, len: usize }

impl<const N: usize> Window<N> {
    const fn new() -> Self { Self { values: [0; N], next: 0, len: 0 } }

    fn push(&mut self, value: i16) {
        self.values[self.next] = value;
        self.next = (self.next + 1) % N;
        self.len = (self.len + 1).min(N);
    }

    fn average(&self) -> Option<i16> {
        let sum: i32 = self.values[..self.len].iter().map(|v| i32::from(*v)).sum(); // i16 would overflow
        (self.len > 0).then(|| (sum / self.len as i32) as i16)
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut window = Window::<3>::new();
    hprintln!("{:?}", window.average());
    for value in [300, 210, 220, 230] {
        window.push(value);
        hprintln!("{} -> {:?}", value, window.average());
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin ex1
```

```text
None
300 -> Some(300)
210 -> Some(255)
220 -> Some(243)
230 -> Some(220)
```

The sum is computed in `i32`: three numbers of 300 would still fit into `i16`, but two hundred of them would not.


</details>

## 2. A formula without fractions

**Task:** a sensor gives a voltage: 10 mV per degree, 500 mV at 0 °C. The ADC has 10 bits, the reference voltage is 3000 mV. Write the translation into tenths of a degree.

<details>
<summary>Hint</summary>


First millivolts with spare precision, division last.


</details>

<details>
<summary>Solution</summary>

The temperature in tenths of a degree equals millivolts minus 500: 10 mV per degree is 1 mV per tenth.

```rust
fn tenths(raw: u16) -> i32 {
    (i32::from(raw) * 3000 + 511) / 1023 - 500
}
```

The biggest number in between is about 3 million, it fits into an `i32`. Adding 511 rounds to the nearest. For `raw = 256` the result is 251, that is 25.1 °C.

</details>

## 3. Behaviour at a panic

**Task:** a controller drives a heater. A panic in the example of the module stops the program in `loop {}`. What is the danger, and what to do?

<details>
<summary>Hint</summary>


What stays on the pin that turns the heater on?


</details>

<details>
<summary>Solution</summary>

The pin keeps its last value: the heater may stay on forever.

The panic handler first turns the heater off, then records the reason and restarts the device (`cortex_m::peripheral::SCB::sys_reset()`). A watchdog timer for hanging without a panic and a separate thermal fuse are needed too: safety cannot be entrusted to the program alone.

</details>
