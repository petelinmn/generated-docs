---
title: "03 · Registers and PAC: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Registers and PAC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## What a PAC costs

`src/bin/cost.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use nrf51_pac::GPIO;
use panic_semihosting as _;

#[unsafe(no_mangle)]
#[inline(never)]
fn fan_on(gpio: &GPIO) {
    gpio.outset.write(|w| w.pin13().set());
}

#[cortex_m_rt::entry]
fn main() -> ! {
    fan_on(&nrf51_pac::Peripherals::take().unwrap().GPIO);
    loop {}
}
```

```bash
cargo build -q --release --bin cost
rust-objdump -d --no-show-raw-insn --disassemble-symbols=fan_on target/thumbv6m-none-eabi/release/cost | tail -n +6
```

```text
00000120 <fan_on>:
     120:      	push	{r7, lr}
     122:      	add	r7, sp, #0x0
     124:      	movs	r0, #0x1
     126:      	lsls	r0, r0, #0xd
     128:      	ldr	r1, [pc, #0x4]          @ 0x130 <fan_on+0x10>
     12a:      	str	r0, [r1]
     12c:      	pop	{r7, pc}
     12e:      	mov	r8, r8
```

Closures, types of fields and references disappeared. What is left is writing a number to an address (`str`) and preparing these two numbers.

## A register block by hand

For a device without a PAC its map is described by a structure:

`src/bin/block.rs`:

```rust
#![no_std]
#![no_main]

use core::mem::offset_of;
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;
use volatile_register::{RO, RW, WO};

/// The random number generator by hand. svd2rust makes the same from a description of a chip.
#[repr(C)]
struct Rng {
    start: WO<u32>,
    stop: WO<u32>,
    _gap1: [u32; 62],
    ready: RW<u32>,
    _gap2: [u32; 256],
    config: RW<u32>,
    value: RO<u32>,
}

// A mistake in a gap is found when building.
const _: () = assert!(offset_of!(Rng, ready) == 0x100 && offset_of!(Rng, value) == 0x508);

const RNG: *const Rng = 0x4000_D000 as *const Rng;

#[cortex_m_rt::entry]
fn main() -> ! {
    // SAFETY: the address and the layout are from the reference manual, there is one user.
    let rng = unsafe { &*RNG };
    // SAFETY: a one starts the task.
    unsafe { rng.start.write(1) }
    while rng.ready.read() == 0 {}
    hprintln!("a byte: {}", rng.value.read() < 256);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin block
```

```text
a byte: true
```

- `#[repr(C)]` keeps the order of fields. Gaps are filled with arrays.
- `RO`, `RW`, `WO` forbid writing to a read-only register and the other way round.
- `offset_of!` in a `const` checks the offsets when building: a mistake in a gap does not reach a board.

A reference `&Rng` to registers is allowed because there is an `UnsafeCell` inside the cells. An ordinary structure with `u32` would allow the compiler to consider the values unchanging.

## Reference

| PAC notation | Effect |
|---|---|
| `reg.read().bits()` | the whole number |
| `reg.read().field().is_x()` | checking a field |
| `reg.write(\|w\| …)` | write everything, the rest gets starting values |
| `reg.modify(\|r, w\| …)` | read, change, write |
| `reg.reset()` | the starting value |
| `Peripherals::take()` | once per run of the program |
| `Peripherals::steal()` | `unsafe`: a copy without a check |
| `UART0::ptr()` | the address of a block, for an interrupt handler |

| Means | What for |
|---|---|
| `svd2rust` | a PAC from an SVD file |
| `svdtools` | fixing the maker's mistakes in an SVD |
| `chiptool` | another generator, used in Embassy |
| `volatile-register`, `tock-registers` | blocks by hand |
| `bitfield-struct` | fields inside a number |

## Gotchas

- **The order of volatile writes** is kept among themselves, but an ordinary write to memory may turn out later. DMA needs a barrier, [module 10](../10-dma-and-power/overview.en.md).
- **`take()` requires a critical section**: without `critical-section-single-core` the program does not link.
- **Two PACs in one project** argue over the vector table. The `rt` feature must be on for one of them.
- **Writing to a switched-off device** is lost silently: first turn on the device or its clock.
- **Mistakes in an SVD** happen: check strange behaviour against the manual.
- **The size of an access** matters: a register may not be written by bytes.

## Interview questions

<details>
<summary>What is memory-mapped I/O?</summary>


Registers of devices are available at addresses, like memory.


</details>

<details>
<summary>What is `volatile` for?</summary>


An access has a consequence outside the program: it may not be thrown out or merged.


</details>

<details>
<summary>Does `volatile` give atomicity?</summary>


No. It is not a means of communication between threads and interrupts.


</details>

<details>
<summary>Where does a PAC come from?</summary>


From the maker's SVD file through the `svd2rust` program.


</details>

<details>
<summary>How does `write` differ from `modify`?</summary>


The first writes the whole register, the second keeps unnamed fields.


</details>

<details>
<summary>Why does `take()` return an `Option`?</summary>


There must be no second owner.


</details>

<details>
<summary>When is `steal()` justified?</summary>


In an interrupt handler or a panic, when it is known that nobody else touches the register.


</details>

<details>
<summary>Why is `bits()` `unsafe`?</summary>


Not every number is allowed for a register.


</details>

<details>
<summary>What is convenient in a pair of SET and CLR?</summary>


It changes one pin without reading: there is nothing to lose at an interrupt.


</details>

<details>
<summary>Why does a register block need `#[repr(C)]`?</summary>


Otherwise the compiler has the right to reorder the fields.


</details>

## Code review checklist

- All accesses to registers are volatile.
- Every `unsafe` has a `SAFETY` with a reference to the manual.
- `modify` does not share a register with an interrupt.
- Waits have a limit.
- A device is passed by ownership, `steal()` is justified.
- Offsets are checked with `offset_of!`.

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [volatile-register](https://docs.rs/volatile-register/latest/volatile_register/)
- [svdtools](https://github.com/rust-embedded/svdtools)
- [The Embedded Rust Book: a first attempt](https://docs.rust-embedded.org/book/peripherals/a-first-attempt.html)
- [Crate cortex-m](https://docs.rs/cortex-m/latest/cortex_m/)
