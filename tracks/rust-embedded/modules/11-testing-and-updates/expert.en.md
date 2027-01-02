---
title: "11 · Testing and firmware updates: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 11 · Testing and firmware updates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A program is tied to an address

Both versions are built from one project but with a different `START`: addresses of functions and constants are written into machine code. An image for slot A does not work in slot B. There are three ways out:

| Way | For | Against |
|---|---|---|
| two images, one for each slot | starting right from the slot | the server chooses which one to send |
| swapping the slots: the new version always moves to A | one image | pages are copied, wear; a journal of copying is needed |
| hardware swapping of banks | one image, at once | not all chips have it |

Swapping is done by `embassy-boot` and MCUboot. They record how many pages have been moved, so they go on after a loss of power.

## Interrupts after the jump

The processor looks for handlers in the vector table. On Cortex-M3 and above the `VTOR` register changes its address, and a bootloader writes the beginning of the slot there. Cortex-M0 has no such register: the table is always at address 0, that is, the bootloader's.

So the bootloader passes the calls on. Its `DefaultHandler` gets the number of an interrupt, reads the address of the running program from the first word of RAM and calls the handler from its table. The second version checks exactly this: `healthy()` calls the `RNG` interrupt and expects its own handler to work.

The price is several tens of ticks for every interrupt. Exceptions like HardFault are not passed on this way: the bootloader handles them.

## An image and an ELF file

Plain bytes get into a slot, which `rust-objcopy -O binary` takes out of the ELF. Loading an ELF by parts is dangerous: the linker has the right to begin a segment before the sections, aligned to 64 KB, and the headers turn out on top of the bootloader. In such a case QEMU reports overlapping regions.

## Security

A CRC protects from interference, not from an attacker: anyone can compute it. Devices in other people's hands need:

1. **A signature** of the image, for example Ed25519. The public key lies in the bootloader, the private one is kept outside the build server.
2. **Protection from a downgrade** to an old version with a known hole: the bootloader keeps the lowest allowed number.
3. **Protection of the bootloader** from writing, and reading Flash closed for a debugger.
4. **A check at every start**, not only at loading.

More on signatures is in the [cryptography](../../../cryptography/overview.en.md) track.

## Reference

| Means | What for |
|---|---|
| `harness = false` | a test is an ordinary program |
| `defmt-test`, `embedded-test` | tests through `probe-rs` |
| `embedded-storage` | common Flash traits |
| `sequential-storage`, `ekv` | settings in Flash with wear levelling |
| `embassy-boot`, MCUboot | a bootloader with a rollback |
| `cargo-fuzz` | random data for parsing commands |

| Property of Flash on nRF51 | Value |
|---|---|
| erasing | by a page of 1 KB |
| writing | by a word of 4 bytes, only 1 → 0 |
| wear | about 20 thousand erasures of a page |
| during erasing | the processor stands still |

## Gotchas

- **Erasing stops the processor** for tens of milliseconds: a UART loses bytes, a motor loses control.
- **Writing over something not erased** gives an "and" of two numbers, without an error.
- **A `static` with the image of the new version** lives only in a learning example: a real image comes in pieces, and its CRC is computed over Flash, not over the received packets.
- **Devices turned on by the bootloader** stay on for the program. Turn them off before the jump.
- **The nRF watchdog** cannot be stopped after the start: the program must feed it even if it does not know about it.
- **Tests in an emulator** do not catch mistakes of time and electricity: a stand is needed too.

## Interview questions

<details>
<summary>Why two slots?</summary>


The working version stays whole at any failure.


</details>

<details>
<summary>When to confirm a new version?</summary>


After a self-check, including the ability to be updated again.


</details>

<details>
<summary>What happens if the power is lost during a write?</summary>


`MAGIC` is written last: without it there is no update, as it were.


</details>

<details>
<summary>Why does an image for slot A not work in B?</summary>


Addresses are written into the code when linking.


</details>

<details>
<summary>What does `VTOR` do?</summary>


Sets the address of the vector table. Cortex-M0 does not have it.


</details>

<details>
<summary>A CRC or a signature?</summary>


A CRC catches interference, a signature catches somebody else's images.


</details>

<details>
<summary>What is protection from a downgrade?</summary>


A ban on starting versions older than a given one.


</details>

<details>
<summary>How to test `no_std` on a computer?</summary>


`#![cfg_attr(not(test), no_std)]` and an ordinary `cargo test`.


</details>

<details>
<summary>What is tested only on a chip?</summary>


Registers, interrupts, the reserve of the stack, timing.


</details>

<details>
<summary>How to keep settings and not wear Flash out?</summary>


Write in a circle into several pages, erase when the room is over.


</details>

## Code review checklist

- The logic of the decision is covered with tests on a computer.
- The order of writes survives a break at any point.
- The mark of a start is set before the jump.
- The confirmation comes after a self-check.
- The image is signed, the version is not lower than allowed.
- The bootloader is tested before the first batch is released.

## Related materials

- [Debugging](../07-debugging/overview.en.md)
- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Tests in Rust](../../../rust/modules/07-testing/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [embassy-boot](https://docs.rs/embassy-boot/latest/embassy_boot/)
- [embedded-storage](https://docs.rs/embedded-storage/latest/embedded_storage/)
- [cargo-binutils: objcopy](https://github.com/rust-embedded/cargo-binutils)
- [RFC 9019: a firmware update architecture for IoT](https://www.rfc-editor.org/rfc/rfc9019.html)
