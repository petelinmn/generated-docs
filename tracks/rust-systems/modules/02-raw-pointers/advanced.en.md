---
title: "02 · Raw pointers: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Raw pointers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Reading is a copy

`ptr::read` copies bytes but does not cancel the owner. There are two owners now:

```rust
fn main() {
    let name = String::from("sencha");
    let copy = unsafe { std::ptr::read(&raw const name) }; // two owners of one text
    println!("{copy}");
} // both are dropped here
```

```text
sencha
error: Undefined Behavior: constructing invalid value of type &mut [u8]: encountered a dangling reference (use-after-free)
   --> /rustc/…/library/core/src/ptr/mod.rs:848:24
    |
848 |     unsafe { drop_glue(&mut *to_drop) }
    |                        ^^^^^^^^^^^^^ Undefined Behavior occurred here
```

Both free one and the same text. This is a **double free**. The program printed the right word and broke only at the end, and without Miri it might not have broken at all.

So after a `read` there is always an answer: who owns it now, and who must forget.

```rust
use std::ptr;

/// Replaces the value and returns the old one, as std::mem::replace does.
fn replace<T>(place: &mut T, new: T) -> T {
    let place: *mut T = place;
    // SAFETY: `place` came from `&mut T`, so it is valid and nobody else sees it.
    // Between read and write nothing can panic, so the value is never dropped twice.
    unsafe {
        let old = ptr::read(place); // now there are two copies…
        ptr::write(place, new); // …and the first one is overwritten without a drop
        old
    }
}

fn main() {
    let mut name = String::from("sencha");
    let old = replace(&mut name, String::from("oolong"));
    println!("{old} → {name}");
}
```

```text
sencha → oolong
```

`write` puts a value **without** destroying the former one. The assignment `*place = new` would first call `drop` for the old one, which has already been taken.

| Operation | The old value | When |
|---|---|---|
| `*p = v` | destroyed | there is a live value in `p` |
| `p.write(v)` | forgotten | `p` is empty or already read |
| `p.read()` | stays as a copy | the old one is not used any more |
| `p.drop_in_place()` | destroyed in place | before freeing the memory |
| `ptr::copy` | — | the pieces may overlap |
| `copy_from_nonoverlapping` | — | they do not overlap |

## NonNull and nodes

A stack of nodes owning each other through pointers:

```rust
use std::ptr::NonNull;

struct Node {
    price: u32,
    next: Option<NonNull<Node>>,
}

struct Stack {
    head: Option<NonNull<Node>>,
}

impl Stack {
    fn push(&mut self, price: u32) {
        let node = Box::new(Node { price, next: self.head });
        self.head = Some(Box::into_non_null(node)); // the Box gave up the ownership
    }

    fn pop(&mut self) -> Option<u32> {
        let node = self.head?;
        // SAFETY: every pointer in the list came from a Box and is taken out only once.
        let node = unsafe { Box::from_non_null(node) };
        self.head = node.next;
        Some(node.price)
    }
}

impl Drop for Stack {
    fn drop(&mut self) {
        while self.pop().is_some() {}
    }
}

fn main() {
    let mut stack = Stack { head: None };
    for price in [450, 900, 1200] {
        stack.push(price);
    }
    println!("{:?} {:?}", stack.pop(), stack.pop());
    println!("Option<NonNull<Node>>: {} bytes", size_of::<Option<NonNull<Node>>>());
}
```

```text
Some(1200) Some(900)
Option<NonNull<Node>>: 8 bytes
```

`NonNull<T>` is a pointer that promises not to be zero: an `Option` around it is free. `Box::into_non_null` gives the ownership away, `Box::from_non_null` takes it back. Take it back as many times as it was given: `Drop` walks over what is left.

## Uninitialised memory

Memory that has just been allocated is not "a garbage number" but a special state. It must not be read at all:

```rust
use std::mem::MaybeUninit;

fn main() {
    let price: u32 = unsafe { MaybeUninit::uninit().assume_init() };
    if price > 100 {
        println!("expensive");
    }
}
```

```text
error: Undefined Behavior: constructing invalid value of type u32: encountered uninitialized memory, but expected an integer
 --> src/main.rs:4:31
  |
4 |     let price: u32 = unsafe { MaybeUninit::uninit().assume_init() };
  |                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
```

The compiler has the right to decide that this does not happen and throw away both branches of the `if`. For such places there is `MaybeUninit<T>`:

```rust
use std::mem::MaybeUninit;

fn squares<const N: usize>() -> [u64; N] {
    let mut cells: [MaybeUninit<u64>; N] = [const { MaybeUninit::uninit() }; N];
    for (i, cell) in cells.iter_mut().enumerate() {
        cell.write((i * i) as u64);
    }
    // SAFETY: the loop wrote every cell.
    cells.map(|cell| unsafe { cell.assume_init() })
}

fn main() {
    println!("{:?}", squares::<6>());
}
```

```text
[0, 1, 4, 9, 16, 25]
```

First all cells are written, then `assume_init` is said. This function checks nothing, it is your promise.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `*p = v` into empty memory | a `drop` of garbage | `p.write(v)` |
| `Box::from_raw` twice | a double free | once per `into_raw` |
| forgotten `from_raw` | a leak | `Drop` |
| `mem::zeroed::<&T>()` | a zero reference is UB at once | `Option<&T>` |
| `mem::uninitialized` | deprecated, almost always UB | `MaybeUninit` |

## Related materials

- [Memory and layout](../01-memory-layout/overview.en.md)
- [Safe abstractions](../03-safe-abstractions/overview.en.md)
- [Unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)

## Sources

- [std::ptr::NonNull](https://doc.rust-lang.org/std/ptr/struct.NonNull.html)
- [std::mem::MaybeUninit](https://doc.rust-lang.org/std/mem/union.MaybeUninit.html)
- [ptr::read](https://doc.rust-lang.org/std/ptr/fn.read.html)
