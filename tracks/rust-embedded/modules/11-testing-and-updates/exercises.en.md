---
title: "Exercises: 11 · Testing and firmware updates"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Testing and firmware updates

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The header of an image

**Task:** there are 16 bytes before an image: the mark `TEA1`, the number of the board, the version, the length. Parse them and refuse if the image is not ours, is for another board, is bigger than a slot or is not newer than the current version.

<details>
<summary>Hint</summary>


`#[derive(PartialOrd)]` compares fields in order.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "version"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord)]
pub struct Version(pub u8, pub u8, pub u16); // compared field by field

#[derive(Debug, PartialEq)]
pub enum Refusal { NotOurs, OtherBoard, TooBig, Older }

/// The header before the program: mark, board, version, length.
pub struct Header { board: u16, pub version: Version, pub length: u32 }

impl Header {
    pub fn parse(bytes: &[u8; 16]) -> Result<Self, Refusal> {
        let [b'T', b'E', b'A', b'1', b0, b1, major, minor, p0, p1, _, _, l @ ..] = *bytes else { return Err(Refusal::NotOurs) };
        Ok(Self { board: u16::from_le_bytes([b0, b1]), version: Version(major, minor, u16::from_le_bytes([p0, p1])), length: u32::from_le_bytes(l) })
    }

    pub fn check(&self, board: u16, current: Version, slot: u32) -> Result<(), Refusal> {
        if self.board != board { return Err(Refusal::OtherBoard) }
        if self.length > slot { return Err(Refusal::TooBig) }
        if self.version <= current { return Err(Refusal::Older) }
        Ok(())
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    const GOOD: [u8; 16] = [b'T', b'E', b'A', b'1', 7, 0, 1, 10, 0, 0, 0, 0, 0, 16, 0, 0];

    fn check(bytes: [u8; 16], current: Version) -> Result<(), Refusal> {
        Header::parse(&bytes)?.check(7, current, 32 * 1024)
    }

    #[test]
    fn takes_only_what_suits() {
        assert_eq!(check(GOOD, Version(1, 9, 3)), Ok(())); // 1.10 is newer than 1.9
        assert_eq!(check(GOOD, Version(1, 10, 0)), Err(Refusal::Older));
        let spoil = |n: usize| { let mut bytes = GOOD; bytes[n] ^= 0x80; check(bytes, Version(1, 0, 0)) };
        assert_eq!(spoil(0), Err(Refusal::NotOurs));
        assert_eq!(spoil(4), Err(Refusal::OtherBoard));
        assert_eq!(spoil(15), Err(Refusal::TooBig));
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Version 1.10 is newer than 1.9: comparing strings would be wrong here. The length is checked before reading the image, otherwise somebody else's number leads the reading beyond Flash.


</details>

## 2. A break at any moment

**Task:** the first version makes five steps: erases slot B, writes the image, erases the page of the record, writes the length and the CRC, writes `MAGIC`. What starts if the power is lost after each of them?

<details>
<summary>Hint</summary>


See whether `MAGIC` is there and whose record it is.


</details>

<details>
<summary>Solution</summary>

| After step | `MAGIC` | Starts |
|---|---|---|
| 1, 2 | left from a previous update or absent | see below |
| 3, 4 | no | A |
| 5 | yes | B on trial |

Steps 1 and 2 are dangerous if there has already been a confirmed update: the record still says "B is confirmed", and the slot is erased. Checking the CRC at every start helps: the decision becomes `Damaged`, and A starts.

It is more reliable to change the order: first erase the record, then the slot. Then the CRC is the second line of defence, not the only one. Besides, a program running from B must not write into B: it needs slot A.

</details>

## 3. A plan of testing

**Task:** the parsing of UART commands and the handler of the door sensor were changed in the controller. What to test and where before sending it to a hundred warehouses?

<details>
<summary>Hint</summary>


Follow the picture from the basics from left to right.


</details>

<details>
<summary>Solution</summary>

1. **A computer:** tests of parsing, including lines that are too long or broken; random data through `cargo-fuzz`; protection from bouncing on a fake pin.
2. **QEMU or a chip in CI:** a door interrupt calls the handler, the reserve of the stack has not shrunk, the size fits into a slot.
3. **A stand:** a real door, UART at the working speed with the fan on, the current in sleep.
4. **The update:** from the previous version to the new one, a loss of power in the middle of a write, a rollback.
5. **A release by parts:** one warehouse for a day, then ten, then the rest. Between the parts look at the number of restarts and the black box records.

</details>
