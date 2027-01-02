---
title: "07 · Debugging: defmt, GDB, HardFault: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Debugging: defmt, GDB, HardFault: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## The price of a log

The same program with ordinary printing through `core::fmt`:

`src/bin/text.rs`:

```rust
#![no_std]
#![no_main]

use core::panic::PanicInfo;
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;

#[derive(Debug)]
#[allow(dead_code)]
enum Fan { Off, On { since: u32 } }

#[derive(Debug)]
#[allow(dead_code)]
struct Room { tenths: i32, fan: Fan }

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("started, limit {} tenths", 250);
    hprintln!("{:?}", Room { tenths: 255, fan: Fan::On { since: 12 } });
    hprintln!("sensor {:#x} is silent, fan {:?}", 0x44, Fan::Off);
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    hprintln!("{}", readings[index]);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! { hprintln!("{}", info); loop {} }
```

```bash
rust-size target/thumbv6m-none-eabi/release/log target/thumbv6m-none-eabi/release/text
```

```text
   text	   data	    bss	    dec	    hex	filename
   6976	      0	     20	   6996	   1b54	target/thumbv6m-none-eabi/release/log
   8572	      0	     12	   8584	   2188	target/thumbv6m-none-eabi/release/text
```

`defmt` is one and a half kilobytes smaller with only four lines, though it includes encoding too. The difference grows with the log: every new `defmt` line is several instructions and a number, and every `core::fmt` line is a text as well. The second gain is time: units of bytes go over the wire instead of tens.

The strings lie in the `.defmt` section of the ELF file, which is not loaded into the controller. The number of a message is the address of the string in this section. That is why a log can be read only with the file the board was flashed from.

## Reference

| `defmt` format | Meaning |
|---|---|
| `{}` | a type with `Format` |
| `{=u8}`, `{=i32}` | a number of a known type, exactly that many bytes |
| `{:#x}`, `{:08b}`, `{:?}` | the look when printing |
| `{=[u8]:a}` | bytes as ASCII |
| `{=0..4}` | bits of a number |
| `{=u32:us}`, `{:ms}` | time |
| `defmt::timestamp!("{}", …)` | a time stamp of every line |
| `Debug2Format(&x)` | printing through `Debug`, expensive |

| GDB command | Effect |
|---|---|
| `break f`, `tbreak`, `watch x` | a stop at a function, a one-time one, at a change |
| `continue`, `next`, `step`, `finish` | go on, a line, inside, to the end of the function |
| `info registers`, `info locals` | registers, variables |
| `x/8xw address` | eight words of memory |
| `monitor …` | a command to the debugger itself: a reset, erasing |

| Crash register (Cortex-M3+) | What is in it |
|---|---|
| `CFSR` | the cause: the bus, memory, an instruction |
| `HFSR` | whether the crash was raised from another one |
| `BFAR`, `MMFAR` | the address that was accessed |

Cortex-M0 has no such registers: the cause is worked out from `pc` and the instruction under it.

## Gotchas

- **A mistake disappears under a debugger.** It changes the timing and turns on clocks that the program forgot to turn on. Check without it too.
- **Sleep turns debugging off** on some chips: the log breaks at the first `wfi`. `probe-rs` with `--connect-under-reset` and a mode of debugging in sleep help.
- **A breakpoint does not stop timers** until this is set up: after `continue` all deadlines are missed.
- **There are few breakpoints** in hardware: four on Cortex-M0.
- **Inlined functions** disappear in `release`: `break name` does not find them, write a file and a line.
- **RTT loses messages** when the debugger does not read them in time; a blocking mode changes the behaviour of the program.

## Interview questions

<details>
<summary>How does `defmt` save Flash?</summary>


The strings stay in the ELF file, a number goes over the wire.


</details>

<details>
<summary>Why keep the ELF of every version?</summary>


Without it neither a log nor crash addresses can be read.


</details>

<details>
<summary>What is a HardFault?</summary>


A processor exception when an instruction cannot be run and there is no more precise handler.


</details>

<details>
<summary>What does a processor put on the stack at an exception?</summary>


`r0`–`r3`, `r12`, `lr`, `pc`, `xpsr`.


</details>

<details>
<summary>How to find a line by `pc`?</summary>


`addr2line -e file.elf address`.


</details>

<details>
<summary>How is RTT better than semihosting?</summary>


It does not stop the processor.


</details>

<details>
<summary>How to learn the cause of a panic without a debugger?</summary>


Write it into memory that survives a reset, or into Flash.


</details>

<details>
<summary>A program works only under a debugger. What to check?</summary>


Semihosting, clocks, races and the start-up time of external chips.


</details>

<details>
<summary>What does a watchdog timer do?</summary>


Restarts the chip if the program has not confirmed its work for a long time.


</details>

<details>
<summary>Where to feed a watchdog?</summary>


In the main loop after checking that all tasks are alive, not in a timer interrupt.


</details>

## Code review checklist

- There is no semihosting in a product.
- HardFault and a panic record the cause and restart.
- The ELF of released versions is kept in CI.
- The watchdog is not fed by an interrupt.
- There are no secrets or personal data in the log.
- Fast loops do not print at every step.

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Interrupts](../05-interrupts/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [defmt: hints](https://defmt.ferrous-systems.com/hints)
- [RTT, SEGGER](https://www.segger.com/products/debug-probes/j-link/technology/about-real-time-transfer/)
- [Crate addr2line](https://docs.rs/addr2line/latest/addr2line/)
- [GDB: documentation](https://sourceware.org/gdb/current/onlinedocs/gdb.html/)
