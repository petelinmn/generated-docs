---
title: "05 · Aliasing and Miri: advanced"
lang: en
track: rust-systems
kind: module
doc: advanced
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Aliasing and Miri: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## A store that gives out references

Names of goods repeat. One wants to store each once and give out `&str` while still adding. With an ordinary `Vec<String>` the compiler refuses: adding requires `&mut`.

```rust
use std::{cell::UnsafeCell, collections::HashMap};

/// Keeps every name once and gives out references that live as long as the store.
#[derive(Default)]
struct Names {
    texts: UnsafeCell<Vec<Box<str>>>, // only grows; the texts themselves never move
}

impl Names {
    fn add(&self, name: &str) -> &str {
        // SAFETY: this `&mut Vec` lives only inside the function, and no code of others runs here.
        // References given out earlier point to the texts and not to the cells of the Vec.
        let texts = unsafe { &mut *self.texts.get() };
        texts.push(name.into());
        let text: *const str = &raw const **texts.last().unwrap();
        // SAFETY: the text lives and does not change while `self` lives.
        unsafe { &*text }
    }
}

fn main() {
    let names = Names::default();
    let mut stock: HashMap<&str, u32> = HashMap::new();
    for line in ["sencha 5", "oolong 3", "puer 7"] {
        let (name, count) = line.split_once(' ').unwrap();
        stock.insert(names.add(name), count.parse().unwrap()); // earlier references stay valid
    }
    println!("{}", stock["sencha"] + stock["puer"]);
}
```

```text
12
```

Why it is right:

- The texts lie in `Box<str>` and do not move even when the `Vec` does.
- The `&mut Vec` lives inside one function, and no foreign code is called at this time.
- The type is not `Sync` because of `UnsafeCell`: a second thread does not enter.
- Nothing is ever removed or changed.

Add a method `clear(&self)`, and the wrapper is broken: the references given out dangle. `clear(&mut self)` is right.

## Two &mut at once

```rust
fn two_mut<T>(values: &mut [T], a: usize, b: usize) -> Option<(&mut T, &mut T)> {
    if a == b || a >= values.len() || b >= values.len() {
        return None;
    }
    let start = values.as_mut_ptr(); // one pointer for the whole slice
    // SAFETY: both indexes are inside and differ, so the places do not overlap.
    Some(unsafe { (&mut *start.add(a), &mut *start.add(b)) })
}

fn main() {
    let mut shelves = [10, 20, 30];
    if let Some((from, to)) = two_mut(&mut shelves, 2, 0) {
        *from -= 5;
        *to += 5;
    }
    println!("{shelves:?}");
    println!("{:?}", two_mut(&mut shelves, 1, 1));
    println!("{:?}", shelves.get_disjoint_mut([0, 2])); // the same in the standard library
}
```

```text
[15, 20, 25]
None
Ok([15, 25])
```

Both pointers come from **one** `start` and not through `&mut values[a]` and `&mut values[b]`: the second such call would end the first reference. The check `a == b` is a part of the proof.

## A Box is the only one too

```rust
struct Order {
    number: Box<u32>,
    pointer: *const u32, // looks at `number`
}

fn open() -> Order {
    let number = Box::new(1001);
    let pointer = &raw const *number;
    Order { number, pointer } // moving the Box: "I am the only one again"
}

fn main() {
    let mut order = open();
    *order.number += 1;
    println!("{}", unsafe { *order.pointer });
}
```

```text
1002
error: Undefined Behavior: attempting deallocation using <583> at alloc1, but that tag does not exist in the borrow stack for this location
    --> /rustc/…/library/alloc/src/boxed.rs:2153:17
     |
2153 |                 self.1.deallocate(From::from(ptr.cast()), layout);
     |                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
help: <583> was created by a Unique retag at offsets [0x0..0x4]
    --> src/main.rs:13:21
     |
  13 |     let mut order = open();
     |                     ^^^^^^
help: <583> was later invalidated at offsets [0x0..0x4] by a read access
    --> src/main.rs:15:29
     |
  15 |     println!("{}", unsafe { *order.pointer });
     |                             ^^^^^^^^^^^^^^
```

`Box<T>` promises the same as `&mut T`. Once it is moved, the pointers taken earlier are invalid though the address has not changed. So structures that refer to themselves keep `NonNull<T>` and not `Box<T>`.

`Vec` and `String` give no such promise about their contents: they can be moved while they do not grow.

## Running Miri

| Command | What it does |
|---|---|
| `cargo +nightly miri test` | all tests |
| `MIRIFLAGS=-Zmiri-many-seeds=0..32` | 32 different orders of threads |
| `-Zmiri-disable-isolation` | allow files and real time |
| `-Zmiri-tree-borrows` | another model, see the [expert theory](expert.en.md) |
| `-Zmiri-ignore-leaks` | do not count a leak as an error |
| `#[cfg_attr(miri, ignore)]` | skip a test that Miri cannot run |

Miri is hundreds of times slower than an ordinary run: data sizes are reduced for it through `cfg!(miri)`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| calling a closure while holding a `&mut` to the contents of an `UnsafeCell` | the closure enters again | finish with the reference first |
| `as_ptr()` and a write | a `*const` from `&self` gives no right to write | `as_mut_ptr()` |
| a pointer to a field from a reference to the field | a right only to this field | from the beginning of the structure |
| keeping a `&mut` and a pointer to the same | the reference hinders | keep only pointers |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Atomics](../06-atomics/overview.en.md)
- [Smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)

## Sources

- [Miri: flags](https://github.com/rust-lang/miri#miri--z-flags-and-environment-variables)
- [slice::get_disjoint_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.get_disjoint_mut)
- [std::boxed: considerations for unsafe code](https://doc.rust-lang.org/std/boxed/index.html#considerations-for-unsafe-code)
