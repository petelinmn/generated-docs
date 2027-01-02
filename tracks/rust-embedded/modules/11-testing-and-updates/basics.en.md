---
title: "11 · Testing and firmware updates: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 11 · Testing and firmware updates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-hal-and-gpio/advanced.en.md), [module 07](../07-debugging/basics.en.md), [tests in Rust](../../../rust/modules/07-testing/overview.en.md) · **Time:** ~40 min

## What this module is about

The controller is ready, and it is going to be installed at a hundred warehouses. A mistake now costs not minutes but a trip with a ladder. By the end of the module the reader can:

- decide what to test on a computer and what on a chip;
- write a test that works inside a controller;
- explain why a device needs a bootloader.

## Model: a rehearsal and a premiere

Actors learn their parts at home: quickly and as many times as they like. Then comes a run on the stage: it is slower, but it shows whether there is enough light and whether the door opens. The premiere is for the audience.

```mermaid
flowchart LR
  A["tests on a computer<br>seconds, hundreds"] --> B["tests on a chip or in QEMU<br>tens"] --> C["a stand with sensors<br>units"] --> D["devices at customers'"]
```

The earlier a mistake is found, the cheaper it is. So logic is moved into a separate crate without registers, like the thermostat in [module 04](../04-hal-and-gpio/advanced.en.md).

| What is tested | Where |
|---|---|
| formulas, parsing of commands, state machines | a computer |
| sensor drivers | a computer, a fake bus |
| registers, interrupts, the reserve of the stack | a chip or QEMU |
| wires, a real sensor, the use of current | a stand |

## Preparation

The files `.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "fan"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
heapless = "0.9"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }

[[test]]
name = "on_chip"
harness = false # no standard library: the file has its own main
```

## A test on a chip

An ordinary `#[test]` requires `std`: threads, output, an exit code. Turn it off with the line `harness = false`, and the test file becomes an ordinary program:

`src/lib.rs`:

```rust
#![no_std]

/// The fan: on above 25.0, off below 23.0.
pub fn fan(on: bool, tenths: i32) -> bool {
    if tenths > 250 { true } else if tenths < 230 { false } else { on }
}
```

`tests/on_chip.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Peripherals, interrupt};
use panic_semihosting as _; // a failed assert prints the place and exits with an error

#[interrupt]
fn RNG() {}

fn keeps_the_state_between_limits() {
    assert!(fan::fan(true, 240));
    assert!(!fan::fan(false, 240));
}

fn the_random_generator_gives_numbers() {
    // SAFETY: tests run one after another, nobody else holds the devices.
    let rng = unsafe { Peripherals::steal() }.RNG;
    rng.tasks_start.write(|w| unsafe { w.bits(1) });
    while rng.events_valrdy.read().bits() == 0 {}
}

fn the_stack_has_reserve() {
    let here = cortex_m::register::msp::read();
    assert!(here - 0x2000_0000 > 8 * 1024, "only {} bytes", here - 0x2000_0000);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let tests: [(&str, fn()); 3] = [
        ("keeps the state between limits", keeps_the_state_between_limits),
        ("the random generator gives numbers", the_random_generator_gives_numbers),
        ("the stack has reserve", the_stack_has_reserve),
    ];
    for (name, test) in tests {
        test();
        hprintln!("ok   {}", name);
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo test -q --test on_chip; echo "exit code $?"
```

```text
ok   keeps the state between limits
ok   the random generator gives numbers
ok   the stack has reserve
exit code 0
```

- `cargo test` builds the program for the controller and runs it through the same `runner` as `cargo run`.
- A failed `assert!` causes a panic. `panic-semihosting` prints the place and ends QEMU with an error, so CI sees the failure.
- The second test touches a real device, the third one measures the [stack](../02-toolchain-and-memory/advanced.en.md). They cannot be checked on a computer.

Ready sets for this are `defmt-test` and `embedded-test`: they restart the chip between tests and work through `probe-rs`.

## What a bootloader is for

A program cannot erase itself and go on working. If the power disappears in the middle of a write, half of the old and half of the new version stay in Flash.

A **bootloader** is a small program that starts first and chooses which of the two versions to run. Flash is divided like this:

| Address | What |
|---|---|
| `0x0000` | the bootloader, 16 KB |
| `0x4000` | a record about an update, a page of 1 KB |
| `0x8000` | slot A, 32 KB: the factory version |
| `0x10000` | slot B, 32 KB: the new version |

The new version is written into slot B while A is working. Switching is one small write. Before it nothing has changed.

The output in the [overview](overview.en.md) shows three starts in a row: the factory version received an update; the new one started on trial and confirmed itself; the third start is already an ordinary one.

## When to use

| | A debugger | The chip's bootloader in ROM | A bootloader of your own | embassy-boot, MCUboot |
|---|---|---|---|---|
| access | a wire | a wire, a button | radio, network, UART | radio, network, UART |
| rollback | no | no | yes, if made | yes |
| signature | no | rarely | if made | yes |

**Does not fit:** a bootloader of your own in a serial product without a reason. Take [embassy-boot](https://docs.rs/embassy-boot/latest/embassy_boot/) or MCUboot: a mistake here costs the whole batch. Writing your own is useful for understanding how they work.

## Try it yourself

<details>
<summary>Change the first `assert!` in `tests/on_chip.rs` to a false one.</summary>


The text of a panic with a line number appears, and the exit code becomes non-zero.


</details>

<details>
<summary>How many versions fit if the program grows to 130 KB?</summary>


One: two slots of 130 KB do not fit into 256. External Flash is needed, or an update through a bootloader that receives over the old version, without a rollback.


</details>

## Beginner mistakes

- ❌ Testing everything only on a board → ✅ logic on a computer.
- ❌ Updating a program over itself → ✅ a second slot.
- ❌ Considering a write successful without a check → ✅ a checksum.
- ❌ Releasing the first batch without a bootloader → ✅ add it before that: it will not be possible later.

## Summary

- Tests on a computer are fast, tests on a chip check what a computer does not have.
- A bootloader chooses between two whole versions.
- Switching happens with one write at the very end.

**Next:** the track is finished. One can go on with [async Rust](../../../rust-async/overview.en.md) or the [internals of an OS](../../../operating-systems/overview.en.md).

## Related materials

- [Debugging](../07-debugging/overview.en.md)
- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [Cargo: harness](https://doc.rust-lang.org/cargo/reference/cargo-targets.html#the-harness-field)
- [defmt-test](https://docs.rs/defmt-test/latest/defmt_test/)
- [embedded-test](https://docs.rs/embedded-test/latest/embedded_test/)
- [embassy-boot](https://docs.rs/embassy-boot/latest/embassy_boot/)
