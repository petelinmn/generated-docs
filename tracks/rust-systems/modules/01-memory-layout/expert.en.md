---
title: "01 · Memory and layout: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Memory and layout: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Layout: computing it yourself

A type that lies as one piece "a counter and items" is described with `Layout`:

```rust
use std::alloc::Layout;

fn main() {
    // A block "counter + items" allocated at once, as in Arc<[T]>.
    let counter = Layout::new::<u32>();
    let items = Layout::array::<u64>(5).expect("the size fits");
    let (both, offset) = counter.extend(items).expect("the size fits");
    let both = both.pad_to_align();

    println!("counter: {} bytes, aligned to {}", counter.size(), counter.align());
    println!("items:   {} bytes, aligned to {}", items.size(), items.align());
    println!("both:    {} bytes, aligned to {}, items start at {offset}", both.size(), both.align());
    println!("too much: {}", Layout::array::<u64>(usize::MAX / 4).is_err());
}
```

```text
counter: 4 bytes, aligned to 4
items:   40 bytes, aligned to 8
both:    48 bytes, aligned to 8, items start at 8
too much: true
```

`extend` inserted four empty bytes between the counter and the items, `pad_to_align` completed the end. `array` checks for overflow: multiplying sizes by hand is a classic security hole.

## Packed structures

```rust
#[repr(C, packed)]
struct Header {
    kind: u8,
    length: u32, // at address 1: not aligned
}

fn main() {
    let header = Header { kind: 1, length: 300 };
    let length = &header.length;
    println!("{} {length}", header.kind);
}
```

```text
error[E0793]: reference to field of packed struct is unaligned
 --> src/main.rs:9:18
  |
9 |     let length = &header.length;
  |                  ^^^^^^^^^^^^^^
  |
  = note: this struct is 1-byte aligned, but the type of this field may require higher alignment
  = note: creating a misaligned reference is undefined behavior (even if that reference is never dereferenced)
  = help: copy the field contents to a local variable, or replace the reference with a raw pointer and use `read_unaligned`/`write_unaligned` (loads and stores via `*p` must be properly aligned even when using raw pointers)
```

`packed` removes padding, and a field gets to a "crooked" address. A reference has to be aligned, so the compiler forbids it. Copying the field, `let length = header.length`, is allowed.

The price: slower on some processors and always inconvenient. For files and the network bytes are parsed field by field.

## Cache lines

A processor takes memory in pieces of 64 bytes, **cache lines**. If two threads change different variables in one line, it travels from core to core. This is **false sharing**:

```rust
use std::{
    sync::atomic::{AtomicU64, Ordering::Relaxed},
    thread,
    time::{Duration, Instant},
};

#[derive(Default)]
struct Close { // both counters are in one cache line
    a: AtomicU64,
    b: AtomicU64,
}

#[derive(Default)]
#[repr(align(128))] // two lines: the processor loads them in pairs
struct Alone(AtomicU64);

#[derive(Default)]
struct Apart {
    a: Alone,
    b: Alone,
}

fn race(a: &AtomicU64, b: &AtomicU64) -> Duration {
    let start = Instant::now();
    thread::scope(|s| {
        for counter in [a, b] {
            s.spawn(move || for _ in 0..50_000_000 { counter.fetch_add(1, Relaxed); });
        }
    });
    start.elapsed()
}

fn main() {
    let (close, apart) = (Close::default(), Apart::default());
    let best = |f: &dyn Fn() -> Duration| (0..3).map(|_| f()).min().unwrap();
    let slow = best(&|| race(&close.a, &close.b));
    let fast = best(&|| race(&apart.a.0, &apart.b.0));
    println!("sizes: {} and {} bytes", size_of::<Close>(), size_of::<Apart>());
    println!("in one line at least twice as slow: {}", slow > fast * 2);
}
```

```text
sizes: 16 and 256 bytes
in one line at least twice as slow: true
```

The program does the same, the only difference is the layout. It is aligned to 128: Intel processors load lines in pairs, and Apple has a line of 128 bytes. A ready wrapper is `CachePadded` from `crossbeam-utils`.

## Reference: what is promised

| | `repr(Rust)` | `repr(C)` |
|---|---|---|
| fields do not overlap, are aligned | yes | yes |
| the order of fields | no | yes |
| two identical structures are laid out alike | no | yes |
| a structure of the same fields but generic | no | yes |
| the size of an enum with data | no | a tag, then a union |

| Type | Promise |
|---|---|
| `[T; N]` | the size is `N * size_of::<T>()`, without gaps |
| `Box<T>`, `&T` with a known size | one address |
| `Vec<T>`, `String` | three words, but the order is not promised |
| `()` and `struct A;` | the size is 0 |

## Gotchas

- **Reading padding** is undefined behaviour: it is uninitialised memory. It must not be sent over the network either: someone's data leak.
- **`repr(C)` of an enum without data** has the size of C's `int`, usually 4 bytes and not 1.
- **A zero-sized type** has an address, but the allocator is not called for it.
- **`size_of_val` of `dyn Trait`** takes the size from the table of methods.
- **A big value made through `Box::new([0; 1 << 20])`** is first built on the stack in a debug build and may overflow it. Take `vec![0; n].into_boxed_slice()`.

## Interview questions

<details>
<summary>Why does a structure of `u8, u64, u16` take 16 and not 11 bytes?</summary>


Alignment, and the size is a multiple of it: 8 + 2 + 1 + 5.


</details>

<details>
<summary>Why 24 with `repr(C)`?</summary>


The order is kept: there are gaps before the `u64` and at the end.


</details>

<details>
<summary>What is copied when a `String` is moved?</summary>


Three words of the header.


</details>

<details>
<summary>The size of `Option<Box<T>>`?</summary>


One word: `None` is a zero address.


</details>

<details>
<summary>Why is `&str` twice as big as `&u8`?</summary>


It also stores the length.


</details>

<details>
<summary>May one take a reference to a field of a `packed` structure?</summary>


No, if the type of the field requires a bigger alignment than the packing.


</details>

<details>
<summary>What is false sharing?</summary>


Different data of different threads in one cache line.


</details>

<details>
<summary>How to reduce an enum with one huge variant?</summary>


Move its contents into a `Box`.


</details>

<details>
<summary>How does `repr(transparent)` differ from `repr(C)`?</summary>


It promises the same layout and passing to functions as the only field has.


</details>

<details>
<summary>How to fix the size of a type?</summary>


With a check `const _: () = assert!(…)`.


</details>

## Code review checklist

- Types seen by C or another process have a `repr`.
- Fields and not the memory of a structure are written to a file and the network.
- A `transmute` is justified and checked by size.
- Arithmetic of sizes goes through `Layout`.
- The size of hot types is fixed by a check.

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Performance and memory in Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [std::alloc::Layout](https://doc.rust-lang.org/std/alloc/struct.Layout.html)
- [Rustonomicon: Other reprs](https://doc.rust-lang.org/nomicon/other-reprs.html)
- [crossbeam: CachePadded](https://docs.rs/crossbeam-utils/latest/crossbeam_utils/struct.CachePadded.html)
