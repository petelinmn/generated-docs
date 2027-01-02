---
title: "10 · DMA and power: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA and power: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Why a borrow does not protect

The library from the [basics](basics.en.md) has a second method, `read_borrowed`. It borrows a buffer and stops the device in `Drop`. It looks reliable:

`src/bin/forget.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, mem};
use cortex_m_semihosting::{debug, hprintln};
use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[inline(never)]
fn start_and_leave(channel: &mut Channel) {
    let mut buffer = [0; 64];
    let transfer = channel.read_borrowed(&mut buffer);
    mem::forget(transfer); // allowed in safe code: drop will not stop the device
} // the buffer is gone, the device keeps writing there

#[inline(never)]
fn prices() -> bool {
    let prices = black_box([100_u8; 64]); // the same place on the stack
    cortex_m::asm::delay(2_000_000);
    black_box(&prices).iter().all(|p| *p == 100)
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    hprintln!("prices are right: {}", prices());
    start_and_leave(&mut channel);
    hprintln!("prices are right: {}", prices());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin forget
```

```text
prices are right: true
prices are right: false
```

`mem::forget` is a safe function. It ended the borrow but did not call `Drop`. The buffer disappeared, and the device damaged the price list in the same place of the stack. There is no `unsafe` in the program, so the interface of the library is to blame.

The rule: **safety may not depend on `Drop` being run**. Two solutions follow.

| Solution | Who does so | The price |
|---|---|---|
| the transfer owns a `'static` buffer | HALs on the `embedded-dma` traits | only a static buffer |
| a borrow and a `Drop` that stops the transfer | Embassy | `mem::forget` of such a future is dangerous, the user must remember it |

## Barriers

`compiler_fence(Release)` before the start does not let the compiler move a write into the buffer after the start command: for the compiler these writes are not connected. `compiler_fence(Acquire)` after the end does not let the buffer be read in advance. On Cortex-M0…M4 this is enough. Cortex-M7 has a cache: before sending it is flushed to memory, after receiving it is invalidated, and buffers are aligned to 32 bytes.

## Real DMA

The second version of micro:bit is built on nRF52833, where UART, SPI and I2C have DMA. An echo over UART looks like this:

`Cargo.toml`:

```toml
[package]
name = "uart-dma"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
embassy-executor = { version = "0.10", features = ["platform-cortex-m", "executor-thread"] }
embassy-nrf = { version = "0.11", features = ["nrf52833", "time-driver-rtc1", "gpiote"] }
panic-halt = "1"
```

`src/main.rs`:

```rust
#![no_std]
#![no_main]

use embassy_executor::Spawner;
use embassy_nrf::{bind_interrupts, peripherals, uarte::{self, Uarte}};
use panic_halt as _;

bind_interrupts!(struct Irqs { UARTE0 => uarte::InterruptHandler<peripherals::UARTE0>; });

#[embassy_executor::main]
async fn main(_spawner: Spawner) {
    let p = embassy_nrf::init(Default::default());
    let uart = Uarte::new(p.UARTE0, p.P1_08, p.P0_06, Irqs, uarte::Config::default());
    let (mut tx, mut rx) = uart.split_with_idle(p.TIMER0, p.PPI_CH0, p.PPI_CH1);

    let mut line = [0; 64];
    loop {
        // DMA fills the buffer, the processor sleeps. Ready when the line is silent.
        let Ok(n) = rx.read_until_idle(&mut line).await else { continue };
        let _ = tx.write_from_ram(&line[..n]).await; // the buffer is in RAM, as EasyDMA needs
    }
}
```

```bash

```

```text
$ cargo build --release && rust-size target/thumbv7em-none-eabihf/release/uart-dma
   text	   data	    bss	    dec	    hex	filename
  10540	     24	    672	  11236	   2be4	target/thumbv7em-none-eabihf/release/uart-dma
```

> ⚠️ Verify: the program was built but not run: QEMU does not imitate nRF52833. The behaviour is described from the documentation of `embassy-nrf`.

- `read_until_idle` ends when the buffer is full or the line is silent. For that it needs a timer and two PPI channels.
- `write_from_ram` does not copy. EasyDMA reads only RAM: a string from Flash would return `Error::BufferNotInRAM`. An ordinary `write` copies the data to RAM in pieces in this case.
- This board has another target, `thumbv7em-none-eabihf`, and its own `memory.x`: 512 KB of Flash and 128 KB of RAM.

## Reference

| DMA setting | Variants |
|---|---|
| direction | device → memory, memory → device, memory → memory |
| size of an element | 1, 2, 4 bytes; must match the register of the device |
| address increment | yes for memory, no for a register |
| mode | once, in a circle, a chain of descriptions |
| events | half, end, error |

| State of a chip | What works | What wakes it up |
|---|---|---|
| work | everything | — |
| sleep (`wfi`) | devices and clocks | any interrupt |
| deep sleep | the RTC clock, a part of RAM | the RTC, a pin |
| off | almost nothing | a pin, through a reset |

Every chip has its own names and currents of states. On nRF deep sleep begins by itself when devices are off; on STM32 the mode is chosen in advance with the `SLEEPDEEP` bit and power registers.

## Gotchas

- **A high-frequency clock left on** for the sake of one timer keeps the chip in light sleep. It is better to wait by the RTC.
- **A debugger gets in the way of measuring current**: disconnect it and switch the power off and on.
- **Short pulses of current** are not seen by a multimeter: a recording meter or a shunt with an oscilloscope is needed.
- **A buffer in memory that DMA cannot reach**: CCM on STM32F4, Flash on nRF.
- **A DMA channel taken by another device**: the connections of channels are in the manual.
- **The `Drop` of a transfer** must wait for the stop, not only ask for it.

## Interview questions

<details>
<summary>What is DMA?</summary>


A block that moves data without the processor.


</details>

<details>
<summary>Why is a `'static` buffer required?</summary>


A device may write longer than any function lives.


</details>

<details>
<summary>Why may one not rely on `Drop`?</summary>


`mem::forget` and cycles of `Rc` are safe, and `Drop` does not run.


</details>

<details>
<summary>What is a barrier before the start for?</summary>


To make writes into the buffer happen before the start.


</details>

<details>
<summary>What does a cache add?</summary>


Memory and the cache diverge: flushing and invalidating are needed.


</details>

<details>
<summary>Why two half-buffers?</summary>


To process one part while the other is being written.


</details>

<details>
<summary>How to count the life of a battery?</summary>


Divide the capacity by the average current over a cycle.


</details>

<details>
<summary>What is dangerous about checking a flag before `wfi`?</summary>


An event between them does not wake up.


</details>

<details>
<summary>Why does `wfi` wake up with closed interrupts?</summary>


A waiting interrupt wakes it up, the `PRIMASK` mask does not prevent it.


</details>

<details>
<summary>A device sleeps, but the current is high. Where to look?</summary>


Floating inputs, pulls, dividers, sensors, the regulator, a connected debugger.


</details>

## Code review checklist

- DMA buffers are static and owned by the transfer.
- There are barriers, and the cache is served if there is one.
- The size of a half is compared with the worst delay.
- The check before sleep is protected.
- The battery calculation is attached and confirmed by measuring.
- Pins and sensors are put in order for sleep.

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Ownership and borrowing](../../../rust/modules/02-ownership-and-borrowing/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [embedded-dma](https://docs.rs/embedded-dma/latest/embedded_dma/)
- [embassy-nrf: EasyDMA](https://github.com/embassy-rs/embassy/blob/main/embassy-nrf/README.md)
- [std::mem::forget](https://doc.rust-lang.org/std/mem/fn.forget.html)
- [Nordic: nRF52833](https://docs.nordicsemi.com/bundle/ps_nrf52833/page/keyfeatures_html5.html)
