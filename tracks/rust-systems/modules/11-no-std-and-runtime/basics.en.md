---
title: "11 · Without the standard library: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Without the standard library: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../08-os-interfaces/overview.en.md), [allocators](../07-allocators/overview.en.md) · **Time:** ~40 min

## What this module is about

Scales at the warehouse pass records in the same form in which the server stores them. One wants the same parsing code on both. But scales have no operating system and therefore no `std`. By the end of the module the reader can:

- say what is in `core`, `alloc` and `std`;
- make a library that builds for any device;
- check this in CI.

## Model: three floors

```mermaid
flowchart TB
  S["std: files, network, threads, time, HashMap"] --> A["alloc: Box, Vec, String, Arc, format!"]
  A --> C["core: types, slices, iterators, Option, fmt, atomics"]
  S -.->|"needs"| O["an operating system"]
  A -.->|"needs"| G["an allocator"]
```

`std` simply shows the contents of the lower floors: `std::mem::swap` and `core::mem::swap` are the same function.

## A library for any device

The feature `std` is on by default and can be turned off:

```toml
[package]
name = "record"
version = "0.1.0"
edition = "2024"

[features]
default = ["std"]
std = []
```

```rust
//! Records of the store. Works on a server and on a scale with 64 KB of memory.
#![cfg_attr(not(feature = "std"), no_std)]

extern crate alloc; // String and Vec without std

use alloc::{string::String, vec::Vec};
use core::fmt;

#[derive(Debug, PartialEq)]
pub enum Error {
    TooShort,
    NotText,
}

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(match self {
            Error::TooShort => "the record is cut off",
            Error::NotText => "the name is not text",
        })
    }
}

impl core::error::Error for Error {} // moved from std to core

/// One byte of length, the name, two bytes of count. No memory from the heap.
pub fn parse(bytes: &[u8]) -> Result<(&str, u16), Error> {
    let (&len, rest) = bytes.split_first().ok_or(Error::TooShort)?;
    let (name, rest) = rest.split_at_checked(len.into()).ok_or(Error::TooShort)?;
    let count = rest.first_chunk().ok_or(Error::TooShort)?;
    Ok((core::str::from_utf8(name).map_err(|_| Error::NotText)?, u16::from_le_bytes(*count)))
}

pub fn encode(name: &str, count: u16) -> Option<Vec<u8>> {
    let mut out = Vec::with_capacity(name.len() + 3);
    out.push(u8::try_from(name.len()).ok()?);
    out.extend(name.bytes());
    out.extend(count.to_le_bytes());
    Some(out)
}

#[cfg(feature = "std")]
pub fn load(path: &std::path::Path) -> std::io::Result<String> {
    std::fs::read_to_string(path)
}

pub fn label(name: &str, count: u16) -> String {
    alloc::format!("{name}: {count}")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn there_and_back() {
        let bytes = encode("sencha", 5).unwrap();
        assert_eq!(parse(&bytes), Ok(("sencha", 5)));
        assert_eq!(parse(&bytes[..4]), Err(Error::TooShort));
    }
}
```

- `cfg_attr(not(feature = "std"), no_std)`: without the feature `std` the library does not see the standard one.
- `extern crate alloc` asks for the middle floor. Its names are not in `core`.
- `parse` asks for no memory: it returns a reference into the input bytes. Such a function suits even places without a heap.
- `load` with files exists only with `std`.
- `core::error::Error` is there since Rust 1.81; earlier it was only in `std`.

```bash
cargo test -q
cargo build -q --no-default-features --target thumbv7m-none-eabi && echo "built for a controller without an OS"
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 0 tests

test result: ok. 0 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

built for a controller without an OS
```

The tests run on an ordinary machine, and the build for `thumbv7m-none-eabi` proves that `std` has not leaked in.

## If you forget

```bash
cargo build -q --target thumbv7m-none-eabi 2>&1 | head -4
```

```text
error[E0463]: can't find crate for `std`
  |
  = note: the `thumbv7m-none-eabi` target may not support the standard library
  = note: `std` is required by `record` because it does not declare `#![no_std]`
```

The target `thumbv7m-none-eabi` is a Cortex-M3 processor **without** an OS (`none`), and there is no standard library for it. A build on your own machine does not show this error: `std` is always there. So CI builds for such a target too.

Most often `std` is brought by a **dependency**: each needs `default-features = false`.

## When to use

| What `core` and `alloc` lack | What to replace it with |
|---|---|
| `HashMap` | `BTreeMap`, the crate `hashbrown` |
| `println!` | `core::fmt::Write` and your own device |
| `Instant`, `SystemTime` | the caller passes time |
| `Mutex` | `critical-section`, `spin` |
| `thread` | interrupts, embassy |
| `f32::sin`, `powf` | the crate `libm` |

**Does not fit:** `no_std` for the sake of the word. If a library opens files, divide it: parsing apart, files apart.

## Try it yourself

<details>
<summary>Remove `extern crate alloc`.</summary>


`use alloc::…` does not find the crate: `alloc` is not linked by itself.


</details>

<details>
<summary>Why does `parse` return `&str` and not `String`?</summary>


To work without a heap. Whoever needs to own calls `to_owned()`.


</details>

## Beginner mistakes

- ❌ A feature `no_std` → ✅ a feature `std`: features must only add.
- ❌ Checking only on your own machine → ✅ a build for a `none` target.
- ❌ `use std::fmt` by habit → ✅ `core::fmt`; `clippy::std_instead_of_core` helps.

## Summary

- `core` ⊂ `alloc` ⊂ `std`.
- `no_std` and a feature `std` are enough for a library.
- A build for `*-none-*` is an honest check.

**Next:** the track ends here. The same `no_std` on a real controller is in the track [Embedded Rust](../../../rust-embedded/overview.en.md).

## Related materials

- [Allocators](../07-allocators/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Embedded Rust](../../../rust-embedded/overview.en.md)
- [Assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [core](https://doc.rust-lang.org/core/)
- [alloc](https://doc.rust-lang.org/alloc/)
- [The Embedded Rust Book: no_std](https://docs.rust-embedded.org/book/intro/no-std.html)
