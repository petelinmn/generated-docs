---
title: "07 · Allocators: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Allocators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [layout](../01-memory-layout/overview.en.md), [raw pointers](../02-raw-pointers/overview.en.md) · **Time:** ~40 min

## What this module is about

`Box::new`, `push`, `format!`, `to_string`: each may ask for memory. One request costs tens of nanoseconds, but the store makes millions of them. By the end of the module the reader can:

- count allocations in their code;
- remove most of them without `unsafe`;
- keep the program from holding too much.

## Model: a warehouse and a storekeeper

The system gives memory in bulk, in pages of 4 KB, like a wholesale base. A storekeeper (the allocator) takes a lot from the base and cuts it small. They remember which shelves are free, and all threads queue up to them.

```mermaid
flowchart LR
  A["Box, Vec, String"] -->|"Layout: size and alignment"| B["allocator"]
  B -->|"pages, seldom"| C["system"]
  B -->|"address"| A
```

Going to the storekeeper for every nail is slow. Taking a box of nails once is fast.

## Counting

`#[global_allocator]` replaces the allocator of the whole program. Here it is the former one with a counter:

```rust
use std::{
    alloc::{GlobalAlloc, Layout, System},
    fmt::Write,
    sync::atomic::{AtomicU64, Ordering::Relaxed},
};

/// The ordinary allocator plus a counter.
struct Counting;

static CALLS: AtomicU64 = AtomicU64::new(0);

// SAFETY: every call goes to System unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        CALLS.fetch_add(1, Relaxed);
        unsafe { System.alloc(layout) }
    }
    unsafe fn dealloc(&self, place: *mut u8, layout: Layout) {
        unsafe { System.dealloc(place, layout) }
    }
    unsafe fn realloc(&self, place: *mut u8, layout: Layout, size: usize) -> *mut u8 {
        CALLS.fetch_add(1, Relaxed);
        unsafe { System.realloc(place, layout, size) }
    }
}

#[global_allocator]
static ALLOCATOR: Counting = Counting;

fn count<T>(name: &str, work: impl FnOnce() -> T) -> T {
    let before = CALLS.load(Relaxed);
    let result = work();
    let calls = CALLS.load(Relaxed) - before;
    println!("{name}: {calls}");
    result
}

fn main() {
    count("push 1000 numbers", || {
        let mut list = Vec::new();
        for n in 0..1000 { list.push(n); }
        list
    });
    count("with_capacity", || {
        let mut list = Vec::with_capacity(1000);
        for n in 0..1000 { list.push(n); }
        list
    });
    count("1000 keys with format!", || {
        (0..1000).map(|n| format!("order:{n}").len()).sum::<usize>()
    });
    count("1000 keys in one buffer", || {
        let mut key = String::new();
        (0..1000).map(|n| {
            key.clear(); // keeps the memory
            write!(key, "order:{n}").unwrap();
            key.len()
        }).sum::<usize>()
    });
    let names = ["sencha", "oolong", "sencha"];
    count("to_string for a comparison", || names.iter().filter(|n| n.to_string() == "sencha").count());
    count("without it", || names.iter().filter(|n| **n == "sencha").count());
}
```

```text
push 1000 numbers: 9
with_capacity: 1
1000 keys with format!: 1000
1000 keys in one buffer: 2
to_string for a comparison: 3
without it: 0
```

| Line | Why so many |
|---|---|
| 9 | a `Vec` doubles: 4, 8, 16 … 1024 |
| 1 | the size is known in advance |
| 1000 | each `format!` is a new string |
| 2 | there is one buffer, it only grew twice |
| 3 | `to_string` for a comparison |
| 0 | `&str` is compared in place |

## How to remove them

| It was | It became |
|---|---|
| `Vec::new()` and `push` | `with_capacity(n)` |
| `format!` in a loop | `write!` into one buffer, `clear()` |
| `to_string()` for a comparison | compare `&str` |
| `collect()` in the middle of a chain | continue the iterator |
| `clone()` of something big | `&T`, `Arc<T>` |
| `lines()` for a million lines | `read_line` into one `String` |

All this is safe code. It seldom comes to an allocator of your own.

## A buffer that grew

`clear` does not return memory. Usually that is what one needs, but one huge request leaves it taken forever:

```rust
fn main() {
    let mut buffer: Vec<u8> = Vec::new();
    buffer.resize(50_000_000, 0); // one huge request
    buffer.clear();
    println!("after clear: {} MB", buffer.capacity() / 1_000_000);
    buffer.shrink_to(64 * 1024);
    println!("after shrink_to: {} KB", buffer.capacity() / 1024);
}
```

```text
after clear: 50 MB
after shrink_to: 64 KB
```

`shrink_to` returns the excess and leaves a sensible reserve.

## When to use

- **Count** when a profile shows `malloc` as a noticeable line.
- **Remove** in code that runs for every request or line.

**Does not fit:** code that runs once at the start. Clarity matters more there than three allocations.

Compared with languages that have a garbage collector: there allocating is cheap, and one pays later for walking over live objects. In Rust one pays at once, but there are no pauses.

## Try it yourself

<details>
<summary>Replace `1000` with `1025` in the first count.</summary>


It becomes 10: one more doubling is needed, up to 2048.


</details>

<details>
<summary>How many allocations does `Vec::<u64>::new()` make?</summary>


None. Memory is taken at the first `push`.


</details>

## Beginner mistakes

- ❌ Writing an allocator at once → ✅ count first.
- ❌ `with_capacity(1_000_000)` "with a reserve" → ✅ by the real size.
- ❌ `shrink_to_fit` after every request → ✅ the memory is asked for again right away.
- ❌ Measuring a debug build → ✅ `--release`.

## Summary

- An allocator costs time; the number of requests is seen through `#[global_allocator]`.
- A reserve of size, a shared buffer and `&str` remove almost everything.
- `clear` keeps memory, `shrink_to` returns it.

**Next:** where the allocator itself takes pages and how else to talk to the system is in [module 08](../08-os-interfaces/overview.en.md).

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [The garbage collector of .NET](../../../dotnet-internals/modules/05-gc/overview.en.md)
- [Virtual memory](../../../operating-systems/modules/07-virtual-memory/overview.en.md)

## Sources

- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book: Heap Allocations](https://nnethercote.github.io/perf-book/heap-allocations.html)
- [Vec: capacity and reallocation](https://doc.rust-lang.org/std/vec/struct.Vec.html#capacity-and-reallocation)
