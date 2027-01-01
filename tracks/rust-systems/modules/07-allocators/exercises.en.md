---
title: "Exercises: 07 · Allocators"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Allocators

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Forbid allocations

**Task:** write an allocator for tests and a function `without_memory(|| …)` that fails if memory was asked for inside.

<details>
<summary>Hint</summary>


A flag per thread. Do not forget that the panic itself asks for memory.


</details>

<details>
<summary>Solution</summary>


```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::cell::Cell;

struct Strict;

thread_local! {
    static FORBIDDEN: Cell<bool> = const { Cell::new(false) };
}

fn check() {
    if FORBIDDEN.get() {
        FORBIDDEN.set(false); // the panic itself needs memory
        panic!("memory was asked for in a place where it must not be");
    }
}

// SAFETY: calls go to System; a panic here is only for tests.
unsafe impl GlobalAlloc for Strict {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        check();
        unsafe { System.alloc(layout) }
    }
    unsafe fn dealloc(&self, place: *mut u8, layout: Layout) {
        unsafe { System.dealloc(place, layout) }
    }
}

#[global_allocator]
static ALLOCATOR: Strict = Strict;

fn without_memory<T>(work: impl FnOnce() -> T) -> T {
    FORBIDDEN.set(true);
    let result = work();
    FORBIDDEN.set(false);
    result
}

fn main() {
    let prices = [450_u64, 900];
    println!("{}", without_memory(|| prices.iter().sum::<u64>()));
    std::panic::set_hook(Box::new(|_| ()));
    println!("caught: {}", std::panic::catch_unwind(|| without_memory(|| prices.to_vec())).is_err());
}
```

```text
1350
caught: true
```

By the contract of `GlobalAlloc` panicking is not allowed, so such an allocator lives only in tests. An `abort` with a message is stricter. The ready crate is `assert_no_alloc`.


</details>

## 2. Find allocations

**Task:** how many allocations per line are there, and how to bring them to zero?

```rust
fn total(text: &str) -> u64 {
    text.lines()
        .map(|l| l.split(';').collect::<Vec<_>>())
        .map(|parts| parts[1].to_string().parse::<u64>().unwrap())
        .sum()
}
```

<details>
<summary>Hint</summary>


Is the whole `Vec` needed? Is the `String` needed?


</details>

<details>
<summary>Solution</summary>

At least two: a `Vec` with the parts and a `String` for the number. Neither is needed: `l.split(';').nth(1)?.parse()` or `l.split_once(';')`. `parse` works with `&str`. Zero is left.

</details>

## 3. An arena or a pool

**Task:** what to choose and why: a) a tree of parsed JSON per request; b) open connections of a server; c) nodes of an LRU cache; d) log lines that are written to a file at once.

<details>
<summary>Hint</summary>


Who dies, and when?


</details>

<details>
<summary>Solution</summary>

- a) an arena: everything dies with the request;
- b) a pool with versions: they come and go one by one, and a number is handy to give to epoll;
- c) a pool: the size is constant, links are numbers of neighbours;
- d) neither: one buffer with `clear`.

</details>
