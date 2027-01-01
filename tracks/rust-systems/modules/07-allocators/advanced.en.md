---
title: "07 · Allocators: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Allocators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## An arena

The data of one request are born together and die together. They can be given out in a row from one block:

```rust
use std::{
    alloc::{Layout, alloc, dealloc, handle_alloc_error},
    cell::Cell,
};

/// Gives out pieces of one block and frees everything at once.
struct Arena {
    block: *mut u8,
    layout: Layout,
    used: Cell<usize>,
}

impl Arena {
    fn new(size: usize) -> Self {
        let layout = Layout::from_size_align(size.max(1), 16).expect("a sensible size");
        // SAFETY: the size is not zero.
        let block = unsafe { alloc(layout) };
        if block.is_null() {
            handle_alloc_error(layout);
        }
        Self { block, layout, used: Cell::new(0) }
    }

    /// `T: Copy` means: nothing to drop, so the arena may simply forget the value.
    fn add<T: Copy>(&self, value: T) -> Option<&mut T> {
        let place = self.reserve(Layout::new::<T>())?.cast::<T>();
        // SAFETY: the piece is ours, aligned and big enough; nobody else will get it.
        unsafe {
            place.write(value);
            Some(&mut *place)
        }
    }

    fn text(&self, text: &str) -> Option<&str> {
        let place = self.reserve(Layout::for_value(text))?;
        // SAFETY: as above; the bytes are copied from a valid str.
        unsafe {
            place.copy_from_nonoverlapping(text.as_ptr(), text.len());
            Some(str::from_utf8_unchecked(std::slice::from_raw_parts(place, text.len())))
        }
    }

    fn reserve(&self, piece: Layout) -> Option<*mut u8> {
        assert!(piece.align() <= 16);
        let start = self.used.get().next_multiple_of(piece.align());
        let end = start.checked_add(piece.size())?;
        if end > self.layout.size() {
            return None;
        }
        self.used.set(end);
        // SAFETY: start <= end <= the size of the block.
        Some(unsafe { self.block.add(start) })
    }

    fn clear(&mut self) { // &mut: the compiler checks that there are no references left
        self.used.set(0);
    }
}

impl Drop for Arena {
    fn drop(&mut self) {
        unsafe { dealloc(self.block, self.layout) } // SAFETY: allocated in `new`
    }
}

#[derive(Debug, Clone, Copy)]
struct Line<'a> { name: &'a str, count: u32 }

fn main() {
    let mut arena = Arena::new(64);
    for request in ["sencha 5", "oolong 3"] {
        let (name, count) = request.split_once(' ').unwrap();
        let line = arena.add(Line { name: arena.text(name).unwrap(), count: count.parse().unwrap() }).unwrap();
        line.count += 1;
        println!("{line:?}, used {} bytes", arena.used.get());
        arena.clear(); // the next request starts from the beginning
    }
    println!("{:?}", arena.add([0_u8; 100]).is_none());
}
```

```text
Line { name: "sencha", count: 6 }, used 32 bytes
Line { name: "oolong", count: 4 }, used 32 bytes
true
```

Three decisions keep it safe:

- **`T: Copy`**: such a value has no destructor, it may be forgotten.
- **`&self` in `add`**: there are several references at once. The pieces do not overlap, so a `&mut` to each is lawful.
- **`&mut self` in `clear`**: the compiler does not let you clear while at least one reference is alive:

```rust
use bumpalo::Bump;

fn main() {
    let mut arena = Bump::new();
    let name = arena.alloc_str("sencha");
    arena.reset();
    println!("{name}");
}
```

```text
error[E0502]: cannot borrow `arena` as mutable because it is also borrowed as immutable
 --> src/main.rs:6:5
  |
5 |     let name = arena.alloc_str("sencha");
  |                ----- immutable borrow occurs here
6 |     arena.reset();
  |     ^^^^^^^^^^^^^ mutable borrow occurs here
7 |     println!("{name}");
  |                ---- immutable borrow later used here
```

The ready library is `bumpalo`. It also takes a new block when the former one ends.

## How much faster

```rust
use std::{hint::black_box, time::{Duration, Instant}};

struct Node { value: u64, next: Option<Box<Node>> }
struct Short<'a> { value: u64, next: Option<&'a Short<'a>> }

fn best(mut work: impl FnMut()) -> Duration {
    (0..5).map(|_| { let t = Instant::now(); work(); t.elapsed() }).min().unwrap()
}

fn main() {
    const N: u64 = 200_000;
    let boxes = best(|| {
        let mut head = None;
        for value in 0..N { head = Some(Box::new(Node { value, next: head.take() })); }
        let mut node: Option<Box<Node>> = head;
        while let Some(mut n) = node { black_box(n.value); node = n.next.take(); } // frees one by one
    });
    let mut arena = bumpalo::Bump::new();
    let bump = best(|| {
        let mut head = None;
        for value in 0..N { head = Some(&*arena.alloc(Short { value, next: head })); }
        let mut node = head;
        while let Some(n) = node { black_box(n.value); node = n.next; }
        arena.reset(); // everything at once
    });
    println!("the arena is at least 3 times faster: {}", boxes > bump * 3);
}
```

```text
the arena is at least 3 times faster: true
```

The gain has two parts: an allocation is a shift of a number, and there is one free for all. Besides, the nodes lie side by side, and the cache works better.

The price: memory does not return until `reset`. For a long-living server an arena is for one request and not for the whole life.

## A pool with numbers

Orders come and go one by one, an arena does not fit. Cells of one size can be used again, and a number is given out instead of a pointer:

```rust
/// Keeps values in one Vec and gives out numbers instead of pointers.
struct Pool<T> {
    cells: Vec<Cell<T>>,
    free: Option<u32>, // the first free cell; each free cell knows the next one
}

struct Cell<T> { version: u32, content: Content<T> }
enum Content<T> { Busy(T), Free(Option<u32>) }

#[derive(Debug, Clone, Copy, PartialEq)]
struct Key { index: u32, version: u32 }

impl<T> Pool<T> {
    fn add(&mut self, value: T) -> Key {
        if let Some(index) = self.free {
            let cell = &mut self.cells[index as usize];
            let Content::Free(next) = cell.content else { unreachable!() };
            self.free = next;
            cell.content = Content::Busy(value);
            return Key { index, version: cell.version };
        }
        self.cells.push(Cell { version: 0, content: Content::Busy(value) });
        Key { index: self.cells.len() as u32 - 1, version: 0 }
    }

    fn get(&self, key: Key) -> Option<&T> {
        match self.cells.get(key.index as usize)? {
            Cell { version, content: Content::Busy(value) } if *version == key.version => Some(value),
            _ => None,
        }
    }

    fn remove(&mut self, key: Key) -> Option<T> {
        self.get(key)?;
        let cell = &mut self.cells[key.index as usize];
        cell.version = cell.version.wrapping_add(1); // old keys are no longer valid
        let old = std::mem::replace(&mut cell.content, Content::Free(self.free));
        self.free = Some(key.index);
        match old { Content::Busy(value) => Some(value), Content::Free(_) => None }
    }
}

fn main() {
    let mut orders = Pool { cells: Vec::new(), free: None };
    let first = orders.add("sencha");
    orders.add("oolong");
    println!("{:?}", orders.remove(first));

    let third = orders.add("puer"); // the same cell, another version
    println!("{first:?} → {:?}", orders.get(first));
    println!("{third:?} → {:?}", orders.get(third));
    println!("{} cells", orders.cells.len());
}
```

```text
Some("sencha")
Key { index: 0, version: 0 } → None
Key { index: 0, version: 1 } → Some("puer")
2 cells
```

- Free cells are linked into a list right inside themselves: no extra memory is needed.
- The **version** grows at a removal, so an old key does not show someone else's order.
- There is not a line of `unsafe` here. This is how graphs and trees with links "up" are written in Rust.

Ready crates: `slab` (without versions), `slotmap` (with versions).

## Another allocator altogether

```rust
#[global_allocator]
static ALLOCATOR: mimalloc::MiMalloc = mimalloc::MiMalloc;
```

It helps where there are many threads and small objects, and most of all in builds for musl, whose allocator holds a common lock. Both time and memory taken are measured: different allocators trade one for the other.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `String`, `Vec` inside `arena.alloc` | their memory leaks | `alloc_str`, `bumpalo::collections` |
| an arena for the whole life of a server | memory only grows | `reset` after a request |
| a number without a version | shows someone else's | `slotmap` |
| two `global_allocator` | does not build | only in a program, not in a library |
| your allocator prints with `println!` | printing asks for memory, a recursion | only atomics |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [The garbage collector of .NET](../../../dotnet-internals/modules/05-gc/overview.en.md)
- [Virtual memory](../../../operating-systems/modules/07-virtual-memory/overview.en.md)

## Sources

- [bumpalo](https://docs.rs/bumpalo/latest/bumpalo/)
- [slotmap](https://docs.rs/slotmap/latest/slotmap/)
- [mimalloc](https://docs.rs/mimalloc/latest/mimalloc/)
