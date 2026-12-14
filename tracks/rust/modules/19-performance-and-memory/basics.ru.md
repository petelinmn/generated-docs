---
title: "19 · Производительность и память: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 19 · Производительность и память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Профили сборки и выделения памяти.

## dev и release

`src/main.rs`:

```rust
use std::hint::black_box;

fn main() {
    println!("debug assertions: {}", cfg!(debug_assertions));
    let value: u8 = black_box(255);
    println!("{}", value + 1);
}
```

```console
$ cargo run -q --release
debug assertions: false
0
$ cargo run -q
debug assertions: true

thread 'main' panicked at src\main.rs:6:20:
attempt to add with overflow
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Отличается не только скорость: в `dev` переполнение целых вызывает панику, в `release` по умолчанию значение заворачивается. Если переполнение возможно, пишите это явно: `checked_add`, `wrapping_add`, `saturating_add`.

## Рост вектора

Эти примеры считают обращения к аллокатору своей обёрткой над системным; сборка с `opt-level=3`.

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    count("push into Vec::new", || {
        let mut v = Vec::new();
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("with_capacity", || {
        let mut v = Vec::with_capacity(1000);
        for i in 0..1000u32 {
            v.push(i);
        }
        v
    });
    count("collect a range", || (0..1000u32).collect::<Vec<_>>());
}
```

```text
push into Vec::new: 9
with_capacity: 1
collect a range: 1
```

## Строки и клонирование

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

use std::fmt::Write;

fn main() {
    let words: Vec<String> = (0..100).map(|i| format!("w{i}")).collect();

    count("clone every word", || words.clone());
    count("borrow every word", || {
        words.iter().map(String::as_str).collect::<Vec<&str>>()
    });
    count("format! then push_str", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            out.push_str(&format!("{word};"));
        }
        out
    });
    count("write! into one buffer", || {
        let mut out = String::with_capacity(1024);
        for word in &words {
            write!(out, "{word};").unwrap();
        }
        out
    });
}
```

```text
clone every word: 101
borrow every word: 1
format! then push_str: 101
write! into one buffer: 1
```

## Переиспользование буфера

```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::hint::black_box;
use std::sync::atomic::{AtomicUsize, Ordering};

static ALLOCATIONS: AtomicUsize = AtomicUsize::new(0);
struct Counting;

// SAFETY: every request is passed to the system allocator unchanged.
unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        ALLOCATIONS.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static GLOBAL: Counting = Counting;

fn count<T>(label: &str, work: impl FnOnce() -> T) {
    let before = ALLOCATIONS.load(Ordering::Relaxed);
    let result = black_box(work());
    let after = ALLOCATIONS.load(Ordering::Relaxed);
    drop(result);
    println!("{label}: {}", after - before);
}

fn main() {
    let input = "alpha\nbeta\ngamma\ndelta\n".repeat(25);

    count("a new String per line", || {
        input
            .lines()
            .map(|line| line.to_uppercase().len())
            .sum::<usize>()
    });
    count("one reused buffer", || {
        let mut buffer = String::with_capacity(16);
        let mut total = 0;
        for line in input.lines() {
            buffer.clear(); // keeps the allocation
            buffer.push_str(line);
            buffer.make_ascii_uppercase();
            total += buffer.len();
        }
        total
    });
}
```

```text
a new String per line: 100
one reused buffer: 1
```

## Ёмкость

```rust
fn main() {
    let mut data: Vec<u8> = Vec::with_capacity(10_000);
    data.extend_from_slice(&[1, 2, 3]);
    data.clear();
    println!(
        "after clear: len {} capacity {}",
        data.len(),
        data.capacity()
    );
    data.shrink_to_fit();
    println!("after shrink: capacity {}", data.capacity());

    let mut queue = vec![1, 2, 3];
    let batch = std::mem::take(&mut queue); // moves the buffer out, no copy
    println!("{batch:?} {queue:?} {}", queue.capacity());
}
```

```text
after clear: len 0 capacity 10000
after shrink: capacity 0
[1, 2, 3] [] 0
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Коллекции и строки](../../modules/04-collections-and-strings/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [18 · Unsafe и FFI](../../modules/18-unsafe-and-ffi/overview.ru.md)
- [Производительность в C#](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность в Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Производительность в Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [rustc: codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)
