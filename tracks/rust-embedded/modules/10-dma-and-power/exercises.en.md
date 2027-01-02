---
title: "Exercises: 10 · DMA and power"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 10 · DMA and power

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Two buffers in turn

**Task:** with the library of the module receive 128 bytes in pieces of 32: while one buffer is being filled, the other is processed. Without `unsafe`.

<details>
<summary>Hint</summary>


`wait` returns both the channel and the full buffer: swap the roles of the buffers.


</details>

<details>
<summary>Solution</summary>


`src/bin/chain.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::singleton;
use cortex_m_semihosting::{debug, hprintln};
use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let mut writing: &'static mut [u8] = singleton!(: [u8; 32] = [0; 32]).unwrap();
    let mut spare: &'static mut [u8] = singleton!(: [u8; 32] = [0; 32]).unwrap();
    let mut total = 0;
    for _ in 0..4 {
        let transfer = channel.read(writing);
        spare.fill(0); // one buffer is filled while the other is processed
        let (free, full) = transfer.wait();
        total += full.iter().filter(|b| **b == 0xAA).count();
        (channel, writing, spare) = (free, spare, full);
    }
    hprintln!("{} bytes", total);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin chain
```

```text
128 bytes
```

Assigning a tuple changes the owners, not the bytes. A busy buffer cannot be forgotten: while a transfer goes on, there is nothing in the `writing` variable.


</details>

## 2. Count a battery

**Task:** a battery of 1200 mAh. Every 10 minutes: 50 ms of work at 8 mA and 2 s of sending at 120 mA. Sleep is 15 µA. How long will the device work? What to improve first?

<details>
<summary>Hint</summary>


Count the charge per cycle in µA·s.


</details>

<details>
<summary>Solution</summary>

Per cycle of 600 s:

| Part | Charge, µA·s | Share |
|---|---|---|
| work | 8000 × 0.05 = 400 | 0.2% |
| sending | 120,000 × 2 = 240,000 | 96% |
| sleep | 15 × 598 ≈ 8970 | 4% |

The average is 249,370 / 600 ≈ 416 µA, the time is 1,200,000 / 416 ≈ 2885 h, that is, about 120 days.

Sending must be improved: collect six measurements and send once an hour. Then the average is ≈ 83 µA and the time is almost five times longer. Saving processor ticks is useless.

</details>

## 3. Find a hole in an interface

**Task:** what is dangerous about this library function?

```rust
pub fn start_read(&mut self, buffer: &mut [u8]) {
    self.regs.ptr.write(buffer.as_mut_ptr() as u32);
    self.regs.len.write(buffer.len() as u32);
    self.regs.start.write(1);
}

pub fn is_done(&self) -> bool { self.regs.done.read() == 1 }
```

<details>
<summary>Hint</summary>


When does the borrow of the buffer end?


</details>

<details>
<summary>Solution</summary>

The borrow ended at the exit from `start_read`. The caller may read, change and free the buffer while the device writes into it, and all of it without `unsafe`.

Fixes, from strict to convenient:

1. Take `&'static mut [u8]` and return a `Transfer` that gives the buffer back in `wait`.
2. Keep the buffers inside the driver and return a `&[u8]` to a ready half, tied to `&mut self`.
3. Leave it as it is but declare the function `unsafe` and describe the condition: the buffer is alive and untouched until `is_done`.

A `compiler_fence(Release)` before `start` and an `Acquire` after `is_done` are needed too.

</details>
