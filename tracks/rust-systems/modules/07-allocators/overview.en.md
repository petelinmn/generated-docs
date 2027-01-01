---
title: "07 · Allocators"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 07-allocators
part: 2
levels: [1, 2, 3, 4]
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Allocators

🌐 [Русский](overview.ru.md) · **English**

> The fastest allocation is the one that does not happen. The second is shifting a number in a block already taken.

## In brief

The module shows how many times a program asks for memory, how to ask less often and how to write an allocator of your own for one task.

## Key ideas

- An allocator is code that divides big pieces from the system into small ones.
- First count allocations, then remove them.
- A buffer that is cleared and not created is the main technique.
- An **arena**: give out in a row, free everything at once.
- A **pool with numbers**: cells of one size, keys instead of pointers.

## Minimal example

```rust
use bumpalo::{Bump, collections::Vec};

fn main() {
    let arena = Bump::new();
    let mut lines = Vec::new_in(&arena); // the cells of the list are in the arena too
    for (name, count) in [("sencha", 5), ("oolong", 3)] {
        lines.push((arena.alloc_str(name) as &str, count));
    }
    println!("{lines:?}");

    let text = arena.alloc(String::from("the destructor will not run"));
    println!("{text}");
}
```

```text
[("sencha", 5), ("oolong", 3)]
the destructor will not run
```

The list and the texts lie in one block of the arena. Destructors of what was put through `alloc` do not run.

## When to use it and when not

| Case | Means |
|---|---|
| an ordinary program | the standard allocator |
| many small things with a common end of life | an arena |
| objects come and go | a pool |
| many threads, a load on memory | mimalloc, jemalloc |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what memory costs, counting allocations, how to remove them |
| [2. Advanced](advanced.en.md) | your own arena, a pool, bumpalo |
| [3. Expert](expert.en.md) | inside an allocator, running out of memory, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 07-allocators level 5` |
| 6. Tests | not created yet — `/learn rust-systems 07-allocators level 6` |

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [The garbage collector of .NET](../../../dotnet-internals/modules/05-gc/overview.en.md)
- [Virtual memory](../../../operating-systems/modules/07-virtual-memory/overview.en.md)
