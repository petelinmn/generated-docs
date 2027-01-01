---
title: "05 · Aliasing and Miri"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 05-aliasing-and-miri
part: 2
levels: [1, 2, 3, 4]
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Aliasing and Miri

🌐 [Русский](overview.ru.md) · **English**

> `&mut` means "nobody but me looks here". The compiler believes it and speeds the code up. Break the promise in `unsafe`, and you get UB even if everything in memory is right.

## In brief

The module explains the rules of references that `unsafe` code has to follow and shows how Miri finds their violations.

## Key ideas

- **Aliasing** is two names for one place in memory.
- `&mut T` is the only access, `&T` means nobody changes it.
- The rule works for references made from raw pointers too.
- Changing through `&T` is possible only inside an `UnsafeCell`.
- Miri checks the rules at every access.

## Minimal example

A `Cell` of your own, a changeable value behind a shared reference:

```rust
use std::cell::UnsafeCell;

/// The same as std::cell::Cell.
struct Cell<T>(UnsafeCell<T>);

impl<T: Copy> Cell<T> {
    fn get(&self) -> T {
        // SAFETY: no references to the inside are ever given out, and the type is not Sync.
        unsafe { *self.0.get() }
    }
    fn set(&self, value: T) {
        // SAFETY: as above.
        unsafe { *self.0.get() = value }
    }
}

fn touch(counter: &Cell<u32>) {
    counter.set(counter.get() + 1);
}

fn main() {
    let opened = Cell(UnsafeCell::new(0));
    touch(&opened);
    touch(&opened);
    println!("{}", opened.get());
}
```

```text
2
```

## When to use it and when not

| Case | What is needed |
|---|---|
| safe code | nothing: the compiler follows the rules |
| `Cell`, `RefCell`, `Mutex` are enough | take them |
| you write a structure with pointers | this module |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | why &mut is the only one, UnsafeCell, running Miri |
| [2. Advanced](advanced.en.md) | a store that gives references, two &mut at once, Box |
| [3. Expert](expert.en.md) | Stacked and Tree Borrows, the limits of Miri, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 05-aliasing-and-miri level 5` |
| 6. Tests | not created yet — `/learn rust-systems 05-aliasing-and-miri level 6` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Atomics](../06-atomics/overview.en.md)
- [Smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)
