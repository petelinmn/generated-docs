---
title: "07 · Debugging: defmt, GDB, HardFault: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Debugging: defmt, GDB, HardFault: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## HardFault: a processor crash

The program `fault.rs` from the [basics](basics.en.md) reads an address where there is nothing. The processor saves eight registers on the stack and calls `HardFault`. The handler prints the most important ones:

```bash

```

```text
$ cargo run --release --bin fault
HardFault: pc 0xec, lr 0xfb, r0 0x30000000
$ arm-none-eabi-addr2line -f -C -e target/thumbv6m-none-eabi/release/fault 0xec 0xfb
core::ptr::read_volatile::<u32>
…/library/core/src/ptr/mod.rs:2159
fault::__cortex_m_rt_main
src/bin/fault.rs:18
```

- `pc` is the address of the instruction at which the crash happened; `lr` is where the function was going to return; `r0` is the first argument, here the wrong address.
- `arm-none-eabi-addr2line` turned the numbers into names and lines.
- The second address is the place after a call, so the line points at the call of `read_sensor`.

Frequent causes:

| Cause | How to recognize it |
|---|---|
| access to an address that does not exist | `pc` points at a read or a write, the address is in a register |
| an unaligned access on Cortex-M0 | the address of a word is not divisible by 4 |
| stack overflow with [flip-link](../02-toolchain-and-memory/advanced.en.md) | `sp` is near the beginning of RAM |
| semihosting without a debugger | `pc` points at a `bkpt` instruction |
| a jump through a wrong function pointer | `pc` is outside Flash |

If `addr2line` answers nonsense like a strange file and line 0, add the key `"-C", "link-arg=-zdead-reloc-in-nonalloc=.debug_*=0xffffffff"` to `rustflags`. The linker leaves thrown-out functions in the debug information with address 0, and in a small program they cover the real ones.

## A black box

A customer has no debugger. The panic writes the cause into memory that [a reset does not clear](../02-toolchain-and-memory/expert.en.md) and restarts the controller:

`src/bin/blackbox.rs`:

```rust
#![no_std]
#![no_main]

use core::{fmt::Write, mem::MaybeUninit, panic::PanicInfo};
use cortex_m::peripheral::SCB;
use cortex_m_semihosting::{debug, hprintln};
use heapless::String;
use nrf51_pac as _;

const MAGIC: u32 = 0xDEAD_10CC;

struct Record { magic: u32, text: String<120> }

/// Not cleared at the start: the reason of a crash survives a reset.
#[unsafe(link_section = ".uninit.BOX")]
static mut BOX: MaybeUninit<Record> = MaybeUninit::uninit();

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    cortex_m::interrupt::disable();
    let mut text = String::new();
    let _ = write!(text, "{info}"); // what does not fit is cut off
    // SAFETY: interrupts are off, nobody else uses the record.
    unsafe { (&raw mut BOX).cast::<Record>().write(Record { magic: MAGIC, text }) }
    SCB::sys_reset()
}

/// Takes the record of the last crash, if there is one.
fn last_crash() -> Option<String<120>> {
    let place = (&raw mut BOX).cast::<Record>();
    // SAFETY: the mark is checked before the text is read; the mark is removed, so this happens once.
    unsafe {
        if (&raw const (*place).magic).read_volatile() != MAGIC { return None }
        (&raw mut (*place).magic).write_volatile(0);
        Some((&raw const (*place).text).read())
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    match last_crash() {
        None => {
            hprintln!("a clean start");
            let count: u32 = core::hint::black_box("12x").parse().expect("a number from the sensor");
            hprintln!("{}", count);
        }
        Some(text) => hprintln!("the last time: {}", text),
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin blackbox
```

```text
a clean start
the last time: panicked at src/bin/blackbox.rs:44:67:
a number from the sensor: ParseIntError { kind: InvalidDigit }
```

One command to run, two lives of the program. In the second it knows why the first one ended and can send the text to a server. The mark is wiped after reading, otherwise one crash gets into reports many times.

Ready variants are `panic-persist` and a write to Flash if the record must survive a loss of power too.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| the default `HardFault` | the board froze silently | a handler of your own: record and restart |
| a panic restarts without a record | endless restarts without a cause | a black box and a counter of restarts |
| the log disappears with the power | a rare mistake is not found | the last events in Flash |
| no watchdog timer | hanging forever without a panic | a watchdog fed by the main loop |

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Interrupts](../05-interrupts/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [cortex-m-rt: ExceptionFrame](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/struct.ExceptionFrame.html)
- [panic-probe](https://docs.rs/panic-probe/latest/panic_probe/)
- [panic-persist](https://docs.rs/panic-persist/latest/panic_persist/)
