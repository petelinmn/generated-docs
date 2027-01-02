---
title: "07 · Debugging: defmt, GDB, HardFault: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Debugging: defmt, GDB, HardFault: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-no-std/basics.en.md), [module 02](../02-toolchain-and-memory/basics.en.md) · **Time:** ~40 min

## What this module is about

The warehouse controller is assembled, but the fan is silent. The board has no screen and no log file. By the end of the module the reader can:

- keep a log through `defmt`;
- stop the program at the needed line;
- look at variables and the chain of calls.

## Model: numbers instead of letters

A polar explorer saves on telegrams. Instead of "the temperature at the warehouse is 25.5, the fan is on" they send "17, 255, 1", and at home there is a book: 17 is "the temperature at the warehouse…".

**defmt** works this way. Lines of the log do not get into the controller: the program sends the number of a line and numbers, and `defmt-print` on the computer finds the text in the file of the program.

```mermaid
flowchart LR
  P["controller"] -->|"a number and values"| D["debugger: RTT"] --> H["defmt-print"] --> S["INFO started, limit 250"]
  E["the ELF file of the program:<br>number → text"] --> H
```

**RTT** is a buffer in RAM that a debugger reads without stopping the processor. In the emulator semihosting takes its place.

## Preparation

`memory.x` is from [module 01](../01-no-std/basics.en.md). In `.cargo/config.toml` add the line `"-C", "link-arg=-Tdefmt.x"` to `rustflags`: it collects the table of strings.

`Cargo.toml`:

```toml
[package]
name = "log"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
defmt = "1"
defmt-semihosting = "0.4"
panic-probe = { version = "1", features = ["print-defmt"] }
nrf51-pac = { version = "0.12", features = ["rt"] }

[profile.release]
debug = true # lines of the code for messages; stays on the computer
```

```bash
cargo install defmt-print
```

On a board with a debugger one tool replaces both the emulator and `defmt-print`: [probe-rs](https://probe.rs/). `runner = "probe-rs run --chip nRF51822_xxAA"` flashes, runs and shows the log, and `defmt-rtt` is used instead of `defmt-semihosting`.

> ⚠️ Verify: running through `probe-rs` needs a board and is described from the documentation; everything else in the module was run in QEMU.

## The log

The code is in the [overview](overview.en.md).

1. The levels are `trace`, `debug`, `info`, `warn`, `error`. The variable `DEFMT_LOG` decides when building which ones get into the program. Without it only errors stay.
2. `#[derive(Format)]` teaches `defmt` to print a type of your own.
3. `{=u8:#x}` names the type of a number: exactly one byte is sent.
4. `panic-probe` prints a panic with the file and the line. Then it causes a processor crash, so that `probe-rs` sees the failure; in the emulator the `HardFault` function at the end of the file handles it.

`sed` in the command is needed only on Windows: there QEMU replaces the byte `0A` with two and damages messages. On Linux it changes nothing.

## Stopping at a line

There is a mistake in the program below: the address of the sensor is wrong.

`src/bin/fault.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_rt::ExceptionFrame;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;

#[inline(never)]
fn read_sensor(address: usize) -> u32 {
    // SAFETY: none: this is the mistake we look for.
    unsafe { (address as *const u32).read_volatile() }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let value = read_sensor(0x3000_0000); // there is nothing at this address
    hprintln!("{}", value);
    loop {}
}

#[cortex_m_rt::exception]
unsafe fn HardFault(frame: &ExceptionFrame) -> ! {
    hprintln!("HardFault: pc {:#x}, lr {:#x}, r0 {:#x}", frame.pc(), frame.lr(), frame.r0());
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

The **GDB** debugger connects to QEMU. The first command starts the emulator with a stopped processor, the second starts the debugger in another window:

```bash
qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -s -S -kernel target/thumbv6m-none-eabi/release/fault
arm-none-eabi-gdb -ex "target remote :1234" target/thumbv6m-none-eabi/release/fault
```

```bash

```

```text
$ arm-none-eabi-gdb target/thumbv6m-none-eabi/release/fault
0x000000a8 in Reset ()
(gdb) break fault.rs:11
Breakpoint 1 at 0xe8: file src/bin/fault.rs, line 13.
(gdb) continue
Breakpoint 1, fault::read_sensor (address=805306368) at src/bin/fault.rs:13
13	    unsafe { (address as *const u32).read_volatile() }
(gdb) backtrace
#0  fault::read_sensor (address=805306368) at src/bin/fault.rs:13
#1  0x000000fa in fault::__cortex_m_rt_main () at src/bin/fault.rs:18
#2  0x00000164 in fault::__cortex_m_rt_main_trampoline () at src/bin/fault.rs:16
(gdb) print/x address
$1 = 0x30000000
(gdb) x/2xw 0
0x0:	0x20004000	0x000000a9
```

- The processor is stopped in `Reset`: `main` has not begun yet.
- `break fault.rs:11` is a breakpoint; GDB chose the nearest line with instructions, 13.
- `backtrace` shows who called whom.
- `print/x address` is a variable: `0x30000000`. By the memory map of the chip there is nothing there, the mistake is found.
- `x/2xw 0` reads two words of Flash from address 0: the stack pointer and the address of `Reset` from the [vector table](../01-no-std/expert.en.md).

`debug = true` in the `release` profile is required: without it there are neither lines nor variables.

## When to use

| | `hprintln!` | `defmt` + RTT | GDB | A logic analyser |
|---|---|---|---|---|
| one message | milliseconds | microseconds | a stop | does not disturb |
| room in Flash | much | little | none | none |
| needs a debugger | yes | yes | yes | no |
| what for | a first experiment | always | an unclear value | signals on wires |

**Does not fit:** a breakpoint in a program that keeps a connection or turns a motor. The rest of the world does not stop. A log helps there.

## Try it yourself

<details>
<summary>Build the log with `DEFMT_LOG=warn`.</summary>


The `INFO` and `DEBUG` lines disappear not only from the screen but from the program too: it becomes smaller.


</details>

<details>
<summary>Set `break rust_begin_unwind` in GDB for a program with a panic.</summary>


The program stops in the panic handler, and `backtrace` shows the guilty line.


</details>

## Beginner mistakes

- ❌ Debugging a `debug` build and releasing a `release` one → ✅ `release` with `debug = true`.
- ❌ Reading a log with somebody else's ELF file → ✅ keep the ELF of every released version.
- ❌ Leaving `DEFMT_LOG` empty and waiting for `info!` → ✅ set the level when building.
- ❌ Printing at every step of a fast loop → ✅ once a second or at a change.

## Summary

- `defmt` gives a detailed log almost for free: the texts stay on the computer.
- GDB answers the question "what is here now".
- The ELF file of a released version is a part of the product.

**Next:** the program does more and more things at once; how to describe them separately is in [module 08](../08-embassy/overview.en.md).

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Interrupts](../05-interrupts/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [defmt book](https://defmt.ferrous-systems.com/)
- [probe-rs](https://probe.rs/docs/overview/about-probe-rs/)
- [QEMU: GDB usage](https://www.qemu.org/docs/master/system/gdb.html)
