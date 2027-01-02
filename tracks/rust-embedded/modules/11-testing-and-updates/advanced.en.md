---
title: "11 · Testing and firmware updates: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 11 · Testing and firmware updates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

An update consists of three projects side by side: `slots` is the common rules, `boot11` is the bootloader, `app11` is two versions of the program.

## A decision without registers

What to start is decided by a pure function. It is easy to test on a computer:

`Cargo.toml`:

```toml
[package]
name = "slots"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

//! Where things are in flash, and which program to start. No registers here: tested on a computer.

pub const PAGE: u32 = 1024; // flash is erased by pages
pub const RECORD: u32 = 0x4000; // a page after the bootloader
pub const A: u32 = 0x8000;
pub const B: u32 = 0x1_0000;
pub const SLOT: u32 = 0x8000;
pub const MAGIC: u32 = 0x5EA5_0001;
/// The word at the beginning of RAM: where the running program starts.
pub const RUNNING: *mut u32 = 0x2000_0000 as *mut u32;

const ERASED: u32 = 0xFFFF_FFFF;

/// The last two words are written later, without erasing: bits go from 1 to 0.
#[repr(C)]
#[derive(Clone, Copy)]
pub struct Record { pub magic: u32, pub length: u32, pub crc: u32, pub tried: u32, pub confirmed: u32 }

#[derive(Debug, PartialEq)]
pub enum Decision { Factory, FirstTry, Confirmed, Damaged, RolledBack }

pub fn decide(record: &Record, crc_of_b: impl FnOnce(u32) -> u32) -> Decision {
    if record.magic != MAGIC || record.length > SLOT { return Decision::Factory }
    let untouched = (record.tried, record.confirmed);
    if untouched == (0, ERASED) { return Decision::RolledBack } // has started and has not reported
    if crc_of_b(record.length) != record.crc { return Decision::Damaged }
    if untouched == (ERASED, ERASED) { Decision::FirstTry } else { Decision::Confirmed }
}

/// CRC-32, as in zip and Ethernet.
pub fn crc32(bytes: &[u8]) -> u32 {
    !bytes.iter().fold(!0, |crc, b| {
        (0..8).fold(crc ^ u32::from(*b), |crc, _| if crc & 1 != 0 { (crc >> 1) ^ 0xEDB8_8320 } else { crc >> 1 })
    })
}

#[cfg(test)]
mod tests {
    use super::*;

    const NEW: Record = Record { magic: MAGIC, length: 100, crc: 7, tried: ERASED, confirmed: ERASED };

    #[test]
    fn crc_is_the_usual_one() { assert_eq!(crc32(b"123456789"), 0xCBF4_3926) }

    #[test]
    fn the_life_of_an_update() {
        let started = Record { tried: 0, ..NEW };
        assert_eq!(decide(&NEW, |_| 7), Decision::FirstTry);
        assert_eq!(decide(&started, |_| 7), Decision::RolledBack);
        assert_eq!(decide(&Record { confirmed: 0, ..started }, |_| 7), Decision::Confirmed);
    }

    #[test]
    fn bad_records_start_the_factory_program() {
        for magic in [0, ERASED] { assert_eq!(decide(&Record { magic, ..NEW }, |_| 7), Decision::Factory) }
        assert_eq!(decide(&Record { length: SLOT + 1, ..NEW }, |_| unreachable!()), Decision::Factory);
        assert_eq!(decide(&NEW, |_| 8), Decision::Damaged);
    }
}
```

```bash
cargo test -q --lib
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The record about an update goes through its states one way:

| `tried` | `confirmed` | What it means | Decision |
|---|---|---|---|
| not written | not written | written, has not been started | `FirstTry`: slot B |
| 0 | not written | has been started, has not confirmed | `RolledBack`: slot A |
| 0 | 0 | works | `Confirmed`: slot B |

Erased Flash is filled with ones. A write can only turn 1 into 0, and erasing returns ones to a whole page at once. That is why the marks are separate words: they are added without erasing, and a loss of power does not spoil the rest.

## The bootloader

`Cargo.toml`:

```toml
[package]
name = "boot"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
slots = { path = "../slots" }
```

`.cargo/config.toml` is from [module 01](../01-no-std/basics.en.md), and `memory.x` is its own:

`memory.x`:

```text
MEMORY
{
  FLASH : ORIGIN = 0x00000000, LENGTH = 16K
  RAM   : ORIGIN = 0x20000010, LENGTH = 16K - 16
}
```

`src/main.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::asm;
use cortex_m_semihosting::hprintln;
use nrf51_pac::NVMC;
use panic_semihosting as _;
use slots::{A, B, Decision, RECORD, RUNNING, Record, crc32, decide};

fn program_in_b(length: u32) -> &'static [u8] {
    // SAFETY: flash is readable, nobody writes it while the bootloader runs.
    unsafe { core::slice::from_raw_parts(B as *const u8, length as usize) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    // SAFETY: any bits are valid numbers.
    let record = unsafe { (RECORD as *const Record).read_volatile() };
    let decision = decide(&record, |length| crc32(program_in_b(length)));
    hprintln!("[boot] {:?}", decision);
    if decision == Decision::FirstTry { mark_tried() }
    start(if matches!(decision, Decision::FirstTry | Decision::Confirmed) { B } else { A })
}

/// Before the start, not after: a program that hangs has no chance to write.
fn mark_tried() {
    // SAFETY: the bootloader is alone here; the word is erased and lies in the page of the record.
    unsafe {
        let nvmc = &*NVMC::ptr();
        nvmc.config.write(|w| w.wen().wen());
        (&raw mut (*(RECORD as *mut Record)).tried).write_volatile(0);
        while nvmc.ready.read().ready().is_busy() {}
        nvmc.config.write(|w| w.wen().ren());
    }
}

fn start(program: u32) -> ! {
    // SAFETY: a table of vectors lies at the beginning of a slot; the word in RAM belongs to nobody else.
    unsafe {
        RUNNING.write_volatile(program);
        asm::bootload(program as *const u32)
    }
}

/// Cortex-M0 always looks into the table at address 0. Passes interrupts on to the running program.
#[cortex_m_rt::exception]
unsafe fn DefaultHandler(number: i16) {
    // SAFETY: after `start` the word holds the address of a table with the same layout.
    unsafe {
        let table = RUNNING.read_volatile() as *const unsafe extern "C" fn();
        (*table.offset(16 + number as isize))()
    }
}
```

- The `tried` mark is set **before** the start: a program that hangs will not be able to write anything.
- `asm::bootload` takes the stack pointer and the address of `Reset` from the beginning of a slot and jumps there.
- The first 16 bytes of RAM are left for communication between the bootloader and the program: the startup code does not touch them.

## The program

`Cargo.toml`:

```toml
[package]
name = "app"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
slots = { path = "../slots" }

[features]
broken = []  # the second version fails at the start
damaged = [] # a byte is spoiled on the way
```

`memory.x`:

```text
MEMORY
{
  FLASH : ORIGIN = START, LENGTH = 32K
  RAM   : ORIGIN = 0x20000010, LENGTH = 16K - 16
}
```

`build.rs`:

```rust
fn main() {
    // A program works only from the addresses it was linked for, so each version has its own.
    println!("cargo::rustc-link-arg-bin=first=--defsym=START=0x8000");
    println!("cargo::rustc-link-arg-bin=second=--defsym=START=0x10000");
    println!("cargo::rerun-if-changed=memory.x");
}
```

`src/lib.rs`:

```rust
#![no_std]

use nrf51_pac::NVMC;
use slots::{RECORD, Record};

/// Writes flash. The callers give only pages of slot B and of the record.
pub struct Flash(pub NVMC);

impl Flash {
    fn wait(&self) { while self.0.ready.read().ready().is_busy() {} }

    pub fn erase(&mut self, page: u32) {
        self.0.config.write(|w| w.wen().een());
        // SAFETY: the page does not belong to the running program.
        self.0.erasepage().write(|w| unsafe { w.bits(page) });
        self.wait();
        self.0.config.write(|w| w.wen().ren());
    }

    pub fn write(&mut self, place: u32, bytes: &[u8]) {
        self.0.config.write(|w| w.wen().wen());
        for (n, part) in bytes.chunks(4).enumerate() {
            let mut word = [0xFF; 4];
            word[..part.len()].copy_from_slice(part);
            // SAFETY: erased flash outside the running program, whole aligned words.
            unsafe { (place as *mut u32).add(n).write_volatile(u32::from_ne_bytes(word)) }
            self.wait();
        }
        self.0.config.write(|w| w.wen().ren());
    }
}

pub fn record() -> Record {
    // SAFETY: any bits are valid numbers.
    unsafe { (RECORD as *const Record).read_volatile() }
}
```

`src/bin/first.rs`:

```rust
#![no_std]
#![no_main]

use app::{Flash, record};
use cortex_m::peripheral::SCB;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::Peripherals;
use panic_semihosting as _;
use slots::{B, MAGIC, PAGE, RECORD, crc32};

/// In place of a radio or UART: the new version lies inside the old one.
static NEW: &[u8] = include_bytes!("../../target/second.bin");

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("[app 1] works");
    if record().magic == MAGIC {
        hprintln!("[app 1] the update was refused, stay");
        debug::exit(debug::EXIT_SUCCESS);
    }
    let mut flash = Flash(Peripherals::take().unwrap().NVMC);
    for page in (B..B + NEW.len() as u32).step_by(PAGE as usize) { flash.erase(page) }
    flash.write(B, NEW);
    if cfg!(feature = "damaged") { flash.write(B + 64, &[0; 4]) }

    flash.erase(RECORD);
    flash.write(RECORD + 4, &(NEW.len() as u32).to_ne_bytes());
    flash.write(RECORD + 8, &crc32(NEW).to_ne_bytes());
    flash.write(RECORD, &MAGIC.to_ne_bytes()); // the last: without it there is no record
    hprintln!("[app 1] the update is written, restart");
    SCB::sys_reset()
}
```

`src/bin/second.rs`:

```rust
#![no_std]
#![no_main]

use app::{Flash, record};
use core::sync::atomic::{AtomicBool, Ordering::*};
use cortex_m::peripheral::{NVIC, SCB};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, interrupt};
use panic_semihosting as _;
use slots::RECORD;

static CALLED: AtomicBool = AtomicBool::new(false);

#[interrupt]
fn RNG() { CALLED.store(true, Release) }

/// Here it is an interrupt, in life also the sensor and the network.
fn healthy() -> bool {
    // SAFETY: the handler is ready.
    unsafe { NVIC::unmask(Interrupt::RNG) }
    NVIC::pend(Interrupt::RNG);
    cortex_m::asm::isb();
    CALLED.load(Acquire)
}

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("[app 2] started");
    if cfg!(feature = "broken") { SCB::sys_reset() } // a watchdog does the same with a hung program
    if record().confirmed != 0 && healthy() {
        Flash(Peripherals::take().unwrap().NVMC).write(RECORD + 16, &[0; 4]);
        hprintln!("[app 2] confirmed, restart");
        SCB::sys_reset()
    }
    hprintln!("[app 2] works");
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

The first version writes the new one into slot B, the check data into the record, and `MAGIC` the last. The second one checks itself and only then confirms. What counts as a check is decided by the product: a connection is made, the sensor answers, the update command works again. The last one matters most: a version that cannot be updated stays forever.

## Three scenarios

`update.sh`:

```bash
# Usage: bash update.sh [broken|damaged]
set -e
R=target/thumbv6m-none-eabi/release
(cd ../boot11 && cargo build -q --release)
mkdir -p target
cargo build -q --release --bin second ${1:+--features $1}
rust-objcopy -O binary $R/second target/second.bin
cargo build -q --release --bin first ${1:+--features $1}
rust-objcopy -O binary $R/first target/first.bin
qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native \
  -kernel ../boot11/$R/boot -device loader,file=target/first.bin,addr=0x8000
```

The versions are built in turn: the second must exist before the first, which contains it. A successful run is shown in the [overview](overview.en.md). A version that restarts instead of working:

```bash
timeout 100 bash update.sh broken
```

```text
[boot] Factory
[app 1] works
[app 1] the update is written, restart
[boot] FirstTry
[app 2] started
[boot] RolledBack
[app 1] works
[app 1] the update was refused, stay
```

A byte damaged on the way:

```bash
timeout 100 bash update.sh damaged
```

```text
[boot] Factory
[app 1] works
[app 1] the update is written, restart
[boot] Damaged
[app 1] works
[app 1] the update was refused, stay
```

In both cases the warehouse goes on working with the old version.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a confirmation as the first line of `main` | a version that does not work is fixed | after a self-check |
| the program itself sets `tried` | an endless restart of a hung version | the bootloader, before the start |
| no watchdog | a hung version does not give way | turn it on in the bootloader |
| the record about an update is together with the program | it is erased with it | a separate page |
| settings change their format | the old version does not understand them after a rollback | a format number, read both |

## Related materials

- [Debugging](../07-debugging/overview.en.md)
- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [cortex-m: bootload](https://docs.rs/cortex-m/latest/cortex_m/asm/fn.bootload.html)
- [embassy-boot: design](https://docs.rs/embassy-boot/latest/embassy_boot/)
- [MCUboot design](https://docs.mcuboot.com/design.html)
