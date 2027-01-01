---
title: "03 · Safe abstractions"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 03-safe-abstractions
part: 1
levels: [1, 2, 3, 4]
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Safe abstractions

🌐 [Русский](overview.ru.md) · **English**

> Inside there are pointers, outside an ordinary safe type. Whoever writes the calling code cannot break it.

## In brief

The module builds a small `Vec` of its own and teaches the main technique of systems Rust: hiding `unsafe` so that safe code cannot break it.

## Key ideas

- An **invariant** is a condition that holds between any two calls.
- Fields are private: only its own module can break the invariant.
- `Drop` returns memory and destroys elements.
- A panic in the middle of work must not leave the type broken.

## Minimal example

```rust
mod store {
    pub struct Names {
        items: Vec<String>,
        current: usize, // invariant: current < items.len()
    }

    impl Names {
        pub fn new(first: &str) -> Self {
            Self { items: vec![first.to_string()], current: 0 }
        }
        pub fn add(&mut self, name: &str) {
            self.items.push(name.to_string());
        }
        pub fn select(&mut self, index: usize) -> bool { // the only way to change `current`
            let ok = index < self.items.len();
            if ok {
                self.current = index;
            }
            ok
        }
        pub fn current(&self) -> &str {
            // SAFETY: current < items.len(): `new` and `select` keep it, and items never shrink.
            unsafe { self.items.get_unchecked(self.current) }
        }
    }
}

fn main() {
    let mut names = store::Names::new("sencha");
    names.add("oolong");
    println!("{} {}", names.select(1), names.current());
    println!("{} {}", names.select(7), names.current());
}
```

```text
true oolong
false oolong
```

## When to use it and when not

| Case | Decision |
|---|---|
| there is a ready safe type | take it |
| your own structure is needed, the speed was measured | a wrapper by this module |
| a C library | a wrapper, [module 04](../04-ffi/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an invariant, your own Vec, Drop |
| [2. Advanced](advanced.en.md) | a panic halfway, an iterator, Send and Sync, PhantomData |
| [3. Expert](expert.en.md) | zero-sized types, variance, checking, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 03-safe-abstractions level 5` |
| 6. Tests | not created yet — `/learn rust-systems 03-safe-abstractions level 6` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Allocators](../07-allocators/overview.en.md)
- [Concurrency in Rust](../../../rust/modules/12-concurrency/overview.en.md)
