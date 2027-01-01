---
title: "01 · Memory and layout"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 01-memory-layout
part: 1
levels: [1, 2, 3, 4]
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Memory and layout

🌐 [Русский](overview.ru.md) · **English**

> The compiler decides where a value lies and how many bytes it takes. A systems programmer knows these decisions and makes them when needed.

## In brief

The module shows how Rust values are laid out in memory: the stack and the heap, size, alignment, empty bytes between fields.

## Key ideas

- Every type has a size and an alignment.
- Rust rearranges fields itself to reduce the gaps.
- `#[repr(C)]` keeps the order as written.
- `String` and `Vec` are a small header and data in the heap.
- `Option<&T>` takes no extra place.

## Minimal example

```rust
use std::mem::{align_of, offset_of, size_of};

#[repr(C)] // keep the order of the fields
struct AsWritten {
    deleted: bool,
    price: u64,
    count: u16,
}

struct Record {
    deleted: bool,
    price: u64,
    count: u16,
}

fn main() {
    println!("u8: {} byte, u64: {} bytes, aligned to {}", size_of::<u8>(), size_of::<u64>(), align_of::<u64>());
    println!("AsWritten: {} bytes", size_of::<AsWritten>());
    println!(
        "  deleted at {}, price at {}, count at {}",
        offset_of!(AsWritten, deleted), offset_of!(AsWritten, price), offset_of!(AsWritten, count)
    );
    println!("Record: {} bytes", size_of::<Record>());
    println!(
        "  price at {}, count at {}, deleted at {}",
        offset_of!(Record, price), offset_of!(Record, count), offset_of!(Record, deleted)
    );
    println!("a million records: {} MB against {} MB", size_of::<AsWritten>(), size_of::<Record>());
}
```

```text
u8: 1 byte, u64: 8 bytes, aligned to 8
AsWritten: 24 bytes
  deleted at 0, price at 8, count at 16
Record: 16 bytes
  price at 0, count at 8, deleted at 10
a million records: 24 MB against 16 MB
```

## When to use it and when not

| Case | Should you think about layout |
|---|---|
| millions of identical records | yes: every byte is multiplied by a million |
| calling C, a device | yes: the order of fields is part of the agreement |
| an ordinary program | no: the compiler copes |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | stack and heap, size, alignment, padding |
| [2. Advanced](advanced.en.md) | repr(C), niches, fat pointers, reading bytes |
| [3. Expert](expert.en.md) | Layout, packed structures, cache lines, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 01-memory-layout level 5` |
| 6. Tests | not created yet — `/learn rust-systems 01-memory-layout level 6` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Performance and memory in Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
