---
title: "Exercises: 01 · Memory and layout"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · Memory and layout

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Compress a record

**Task:** a `repr(C)` structure takes 32 bytes. Rearrange the fields to make it 16.

<details>
<summary>Hint</summary>


From the bigger alignment to the smaller.


</details>

<details>
<summary>Solution</summary>


```rust
use std::mem::offset_of;

#[repr(C)]
struct Before {
    kind: u8,
    created: u64,
    deleted: bool,
    count: u32,
    shelf: u16,
}

#[repr(C)]
struct After { // from big to small
    created: u64,
    count: u32,
    shelf: u16,
    kind: u8,
    deleted: bool,
}

fn main() {
    println!("{} → {}", size_of::<Before>(), size_of::<After>());
    println!("the last field of After ends at {}", offset_of!(After, deleted) + 1);
}
```

```text
32 → 16
the last field of After ends at 16
```

If `repr(C)` is not needed, Rust does this itself.


</details>

## 2. How many empty bytes

**Task:** a record in a file has to begin at an address that is a multiple of 8. Write a function returning the number of padding bytes.

<details>
<summary>Hint</summary>


The alignment is a power of two, the remainder is taken with `&`.


</details>

<details>
<summary>Solution</summary>


```rust
/// Number of padding bytes to put after `len` bytes so that the next record is aligned.
const fn padding(len: usize, align: usize) -> usize {
    assert!(align.is_power_of_two());
    len.wrapping_neg() & (align - 1)
}

fn main() {
    for len in [0, 1, 7, 8, 13] {
        println!("{len} + {} = {}", padding(len, 8), len + padding(len, 8));
    }
}
```

```text
0 + 0 = 0
1 + 7 = 8
7 + 1 = 8
8 + 0 = 8
13 + 3 = 16
```

`len.next_multiple_of(8) - len` does the same.


</details>

## 3. Estimate memory

**Task:** the store has 10 million keys of 12 letters and `u64` numbers. How much memory does `Vec<(String, u64)>` take? What to choose to reduce it?

<details>
<summary>Hint</summary>


The header of a string, the number, an allocation in the heap.


</details>

<details>
<summary>Solution</summary>

- The tuple: 24 + 8 = 32 bytes → 320 MB.
- The text: 12 bytes, but an ordinary allocator rounds up to 16 and more and may keep a header of its own → about 160–320 MB.

In total 500–600 MB and 10 million allocations.

Better: all texts in one `Vec<u8>` (120 MB), a record is `{ value: u64, start: u32, len: u32 }`, 16 bytes (160 MB). In total 280 MB and two allocations. For short keys there are ready types that keep the text inside the header (`compact_str`).

</details>
