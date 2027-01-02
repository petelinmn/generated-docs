---
title: "11 · Testing and firmware updates"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 11-testing-and-updates
part: 3
levels: [1, 2, 3, 4]
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 11 · Testing and firmware updates

🌐 [Русский](overview.ru.md) · **English**

> A hundred controllers hang under the ceilings of warehouses. New firmware must reach each of them, and a failed one must remove itself.

## In brief

The module shows how to test firmware on a computer and on a chip and how to update it by parts so that a device does not turn into a brick.

## Key ideas

- Logic is tested on a computer, devices and memory on a chip or in an emulator.
- A bootloader is a small program at the beginning of Flash that is not updated.
- A new version is written into the free slot, the old one stays whole.
- A checksum catches a damaged transfer, a confirmation catches a version that does not work.
- If it has not confirmed itself, the old one returns at the next start.

## Minimal example

```bash
timeout 100 bash update.sh
```

```text
[boot] Factory
[app 1] works
[app 1] the update is written, restart
[boot] FirstTry
[app 2] started
[app 2] confirmed, restart
[boot] Confirmed
[app 2] started
[app 2] works
```

The bootloader, the first and the second versions are from the [advanced part](advanced.en.md).

## When to use it and when not

| Case | Means |
|---|---|
| one device on the desk | flash through a debugger |
| devices at customers' | a bootloader, two slots, a signature |
| the program takes more than half of Flash | external Flash for the new version |
| checking a formula | an ordinary `cargo test` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tests on a computer and on a chip |
| [2. Advanced](advanced.en.md) | a bootloader, two slots, a rollback |
| [3. Expert](expert.en.md) | interrupts and addresses in an update, security, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 11-testing-and-updates level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 11-testing-and-updates level 6` |

## Related materials

- [Debugging](../07-debugging/overview.en.md)
- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)
