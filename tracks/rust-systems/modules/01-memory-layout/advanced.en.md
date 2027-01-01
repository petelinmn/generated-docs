---
title: "01 · Memory and layout: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Memory and layout: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Fat pointers

A reference to a number is one address. A reference to a slice also needs a size, a reference to a trait needs a table of methods:

```rust
use std::fmt::Display;

fn main() {
    println!("&u64          {}", size_of::<&u64>());
    println!("&[u64]        {}  address + length", size_of::<&[u64]>());
    println!("&str          {}  address + length", size_of::<&str>());
    println!("&dyn Display  {}  address + table of methods", size_of::<&dyn Display>());
    println!("String        {}  address + length + capacity", size_of::<String>());
    println!("Box<str>      {}  address + length", size_of::<Box<str>>());
}
```

```text
&u64          8
&[u64]        16  address + length
&str          16  address + length
&dyn Display  16  address + table of methods
String        24  address + length + capacity
Box<str>      16  address + length
```

So `Box<str>` is 8 bytes shorter than `String`: there is no capacity, it cannot grow. For a million unchanging names it is 8 MB.

## Niches

`Option<u32>` takes 8 bytes: four for the number and four for the mark with padding. But if a type has an **impossible** value, Rust hides `None` there:

```rust
use std::num::NonZeroU32;

#[allow(dead_code)]
enum State {
    New,
    Paid(Box<u64>),
    Cancelled,
}

fn main() {
    println!("u32 {} | Option<u32> {}", size_of::<u32>(), size_of::<Option<u32>>());
    println!("NonZeroU32 {} | Option<NonZeroU32> {}", size_of::<NonZeroU32>(), size_of::<Option<NonZeroU32>>());
    println!("&u8 {} | Option<&u8> {}", size_of::<&u8>(), size_of::<Option<&u8>>());
    println!("bool {} | Option<Option<bool>> {}", size_of::<bool>(), size_of::<Option<Option<bool>>>());
    println!("State with a Box inside: {}", size_of::<State>());

    // None of a reference is a zero address: this is promised by the language.
    let nothing: Option<&u8> = None;
    let address: usize = unsafe { std::mem::transmute(nothing) };
    println!("None is {address}");
}
```

```text
u32 4 | Option<u32> 8
NonZeroU32 4 | Option<NonZeroU32> 4
&u8 8 | Option<&u8> 8
bool 1 | Option<Option<bool>> 1
State with a Box inside: 16
None is 0
```

- A reference is never zero, so zero means `None`.
- `NonZeroU32` is a number that promises not to be zero. An order number is often such: `Option` is free.
- `bool` uses 0 and 1, the other 254 values are free.

That `None` of `Option<&T>`, `Option<Box<T>>`, `Option<NonNull<T>>` is a zero address is promised by the language. Passing pointers to C rests on it. The other niches are a decision of the compiler, and `unsafe` code must not rely on them.

## Writing to a file

The header of a record of the store is read field by field with a known byte order:

```rust
/// The header of a record in the file of the store: 12 bytes, little-endian.
#[derive(Debug, PartialEq)]
struct Header {
    checksum: u32,
    key_len: u32,
    value_len: u32,
}

impl Header {
    const SIZE: usize = 12;

    fn to_bytes(&self) -> [u8; Self::SIZE] {
        let mut out = [0; Self::SIZE];
        out[0..4].copy_from_slice(&self.checksum.to_le_bytes());
        out[4..8].copy_from_slice(&self.key_len.to_le_bytes());
        out[8..12].copy_from_slice(&self.value_len.to_le_bytes());
        out
    }

    fn parse(bytes: &[u8]) -> Option<Self> {
        let field = |at: usize| Some(u32::from_le_bytes(*bytes.get(at..)?.first_chunk()?));
        Some(Self { checksum: field(0)?, key_len: field(4)?, value_len: field(8)? })
    }
}

fn main() {
    let header = Header { checksum: 0xCAFE, key_len: 6, value_len: 300 };
    let bytes = header.to_bytes();
    println!("{bytes:02x?}");
    println!("{:?}", Header::parse(&bytes));
    println!("{:?}", Header::parse(&bytes[..7]));
}
```

```text
[fe, ca, 00, 00, 06, 00, 00, 00, 2c, 01, 00, 00]
Some(Header { checksum: 51966, key_len: 6, value_len: 300 })
None
```

`2c 01` is 300: the lowest byte first (**little-endian**). A short input gives `None` and not a panic or someone else's memory. There is no line of `unsafe`, and the compiler turns such reading into one load.

The `zerocopy` library does the same without copying, checking at compile time that a type has no padding.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `transmute` of a structure into bytes | reading padding is undefined behaviour | field by field or `zerocopy` |
| `transmute` between two `repr(Rust)` | the order of fields differs | `repr(C)` |
| an enum from a byte through `transmute` | an unknown variant is undefined behaviour | `match` or `TryFrom` |
| a huge variant in an enum | all variants have the same size | a `Box` inside |
| the machine's byte order in a file | cannot be read on another one | `to_le_bytes` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Performance and memory in Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Option: representation](https://doc.rust-lang.org/std/option/index.html#representation)
- [std::num::NonZero](https://doc.rust-lang.org/std/num/struct.NonZero.html)
- [zerocopy](https://docs.rs/zerocopy/latest/zerocopy/)
