---
title: "03 · Safe abstractions: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Safe abstractions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [raw pointers](../02-raw-pointers/overview.en.md), [traits](../../../rust/modules/08-traits-and-generics/overview.en.md) · **Time:** ~50 min

## What this module is about

The store needs a growing list of records. One can hand pointers to everyone who works with it, and then a mistake anywhere in the program spoils memory. Or one can hide them in one type of a hundred lines and check only these hundred lines. By the end of the module the reader can:

- formulate an invariant and protect it;
- write a list that allocates memory;
- return memory in `Drop`.

## Model: a socket in a wall

Behind the wall there are live wires. Outside there is a socket one cannot put a finger into. The electrician (the author of the module) works with the wires and answers for them. The tenant just turns the kettle on.

The property "safe code does not cause UB whatever it does" is called **soundness**. If even one safe call can lead to UB, the wrapper is to blame and not the caller.

```mermaid
flowchart LR
  U["any safe code"] --> P["public functions<br>check the input"] --> I["the invariant"] --> X["unsafe"]
```

## An invariant

The example from the [overview](overview.en.md) states an invariant: `current < items.len()`. `get_unchecked`, reading without a check, rests on it.

Who can break it? Only code that sees the field `current`. The field is private, so it is only the module `store`. So the **whole module** is checked and not one `unsafe` block: the line `self.current = index` is safe, but a mistake in it breaks the reading.

Make the field `pub`, and the wrapper is wrong though no `unsafe` has changed.

## A list of your own

```rust
use std::{
    alloc::{Layout, alloc, dealloc, handle_alloc_error, realloc},
    ops::Deref,
    ptr::{self, NonNull},
};

/// A growing list, a small copy of Vec<T>.
///
/// Invariant: `start` points to memory for `capacity` elements (or dangles if it is 0),
/// the first `len` of them are initialised, `len <= capacity`.
pub struct List<T> {
    start: NonNull<T>,
    capacity: usize,
    len: usize,
}

impl<T> List<T> {
    pub fn new() -> Self {
        assert!(size_of::<T>() != 0, "zero-sized types are not supported");
        Self { start: NonNull::dangling(), capacity: 0, len: 0 }
    }

    fn grow(&mut self) {
        let capacity = if self.capacity == 0 { 4 } else { self.capacity * 2 };
        let layout = Layout::array::<T>(capacity).expect("the list is too big");
        // SAFETY: the size is not zero; the old block was allocated here with the old layout.
        let new = unsafe {
            if self.capacity == 0 {
                alloc(layout)
            } else {
                let old = Layout::array::<T>(self.capacity).unwrap();
                realloc(self.start.as_ptr().cast(), old, layout.size())
            }
        };
        let Some(start) = NonNull::new(new.cast()) else { handle_alloc_error(layout) };
        self.start = start;
        self.capacity = capacity;
    }

    pub fn push(&mut self, value: T) {
        if self.len == self.capacity {
            self.grow();
        }
        // SAFETY: len < capacity, the cell is ours and empty, so nothing must be dropped.
        unsafe { self.start.add(self.len).write(value) };
        self.len += 1;
    }

    pub fn pop(&mut self) -> Option<T> {
        if self.len == 0 {
            return None;
        }
        self.len -= 1;
        // SAFETY: the cell was initialised, and it is now outside of len: nobody reads it again.
        Some(unsafe { self.start.add(self.len).read() })
    }
}

impl<T> Deref for List<T> {
    type Target = [T];
    fn deref(&self) -> &[T] {
        // SAFETY: the first len elements are initialised; the slice lives as long as &self.
        unsafe { std::slice::from_raw_parts(self.start.as_ptr(), self.len) }
    }
}

impl<T> Drop for List<T> {
    fn drop(&mut self) {
        if self.capacity == 0 {
            return;
        }
        // SAFETY: first the elements, then the memory, with the layout it was allocated with.
        unsafe {
            ptr::slice_from_raw_parts_mut(self.start.as_ptr(), self.len).drop_in_place();
            dealloc(self.start.as_ptr().cast(), Layout::array::<T>(self.capacity).unwrap());
        }
    }
}

fn main() {
    let mut names = List::new();
    for name in ["sencha", "oolong", "puer", "matcha", "gyokuro"] {
        names.push(name.to_string());
    }
    println!("{:?}, the memory is for {}", names.pop(), names.capacity);
    println!("{} names, the longest has {:?} letters", names.len(), names.iter().map(|n| n.len()).max());
}
```

```text
Some("gyokuro"), the memory is for 8
4 names, the longest has Some(6) letters
```

The walkthrough:

- **`grow`** doubles the place. First `alloc`, then `realloc`: it may move the elements to another place. If there is no memory, `handle_alloc_error` stops the program.
- **`push`** writes through `write`: the cell is empty, there is nothing to destroy.
- **`pop`** first decreases `len`, then reads: from this moment the cell is "empty" again, and `Drop` does not touch it.
- **`Deref`** gives a slice, and the list gets `iter`, `len`, `first`, sorting and indexes for free.
- **`Drop`** destroys the elements, then returns memory with **the same** `Layout`.

Five strings are destroyed, the memory is returned: Miri, with which the example was checked, would report a leak.

## When to use

| Instead of your own | When it is enough |
|---|---|
| `Vec`, `VecDeque` | almost always |
| `smallvec`, `arrayvec` | the list is short, the heap is a pity |
| `slab`, `slotmap` | stable numbers are needed |
| `bumpalo` | everything lives and dies together |

**Does not fit:** writing `unsafe` for speed without measuring: the safe variant is often not slower.

## Try it yourself

<details>
<summary>Remove the line with `drop_in_place` in `Drop` and run Miri.</summary>


The memory of the list returns, and the texts of the strings do not: "memory leaked".


</details>

<details>
<summary>Swap the reading and the decrease of `len` in `pop`.</summary>


Nothing changes here: there is nothing to fail between them. But the habit "exclude the cell first" saves when there is foreign code between them.


</details>

## Beginner mistakes

- ❌ `pub` fields in a type with `unsafe` → ✅ functions with a check.
- ❌ An invariant in your head → ✅ in a comment to the type.
- ❌ Freeing with another `Layout` → ✅ compute it as when allocating.
- ❌ Forgetting to destroy the elements → ✅ `drop_in_place` before `dealloc`.

## Summary

- The invariant is written down, the fields are private, the whole module is checked.
- `write` puts, `read` takes, `len` says what is alive.
- `Deref` to a slice gives a ready interface.

**Next:** the same border, but on the other side there is C: [module 04](../04-ffi/overview.en.md).

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Allocators](../07-allocators/overview.en.md)
- [Concurrency in Rust](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [Rustonomicon: Implementing Vec](https://doc.rust-lang.org/nomicon/vec/vec.html)
- [std::alloc](https://doc.rust-lang.org/std/alloc/)
- [Rustonomicon: Working with unsafe](https://doc.rust-lang.org/nomicon/working-with-unsafe.html)
