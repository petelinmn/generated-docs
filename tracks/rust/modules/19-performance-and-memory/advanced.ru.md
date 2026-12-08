---
title: "19 · Производительность и память: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 19 · Производительность и память: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Размер и выравнивание

```rust
use std::num::NonZeroU32;

#[allow(dead_code)]
struct Rust {
    a: u8,
    b: u32,
    c: u8,
}

#[allow(dead_code)]
#[repr(C)]
struct C {
    a: u8,
    b: u32,
    c: u8,
}

macro_rules! show {
    ($($t:ty),*) => {
        $( println!("{:<22} {:>3} bytes, align {}", stringify!($t), size_of::<$t>(), align_of::<$t>()); )*
    };
}

fn main() {
    show!(Rust, C);
    show!(u32, Option<u32>, Option<NonZeroU32>);
    show!(bool, Option<bool>, char, Option<char>);
    show!(Vec<u8>, Option<Vec<u8>>, &str, Box<u8>);
}
```

```text
Rust                     8 bytes, align 4
C                       12 bytes, align 4
u32                      4 bytes, align 4
Option<u32>              8 bytes, align 4
Option<NonZeroU32>       4 bytes, align 4
bool                     1 bytes, align 1
Option<bool>             1 bytes, align 1
char                     4 bytes, align 4
Option<char>             4 bytes, align 4
Vec<u8>                 24 bytes, align 8
Option<Vec<u8>>         24 bytes, align 8
&str                    16 bytes, align 8
Box<u8>                  8 bytes, align 8
```

Компилятор переставляет поля обычной структуры, чтобы уменьшить пустоты, а `repr(C)` сохраняет порядок объявления. Если у типа есть недопустимые значения (ниша), `Option` прячет `None` в них.

> ⚠️ Проверить: 

## Большие варианты

```rust
#[allow(dead_code)]
enum Inline {
    Small(u8),
    Large([u8; 1024]),
}

#[allow(dead_code)]
enum Boxed {
    Small(u8),
    Large(Box<[u8; 1024]>),
}

fn main() {
    println!("{} {}", size_of::<Inline>(), size_of::<Boxed>());
    // Every element pays for the largest variant.
    println!("{}", size_of::<Inline>() * 1000);
}
```

```text
1025 16
1025000
```

## Измерение

```rust
use std::collections::HashSet;
use std::hint::black_box;
use std::time::{Duration, Instant};

fn measure(work: impl Fn() -> bool) -> Duration {
    // The best of several runs is less sensitive to noise than one run.
    (0..5)
        .map(|_| {
            let start = Instant::now();
            for _ in 0..1000 {
                black_box(work());
            }
            start.elapsed()
        })
        .min()
        .unwrap()
}

fn main() {
    let list: Vec<u64> = (0..100_000).collect();
    let set: HashSet<u64> = list.iter().copied().collect();

    let linear = measure(|| list.contains(black_box(&99_999)));
    let hashed = measure(|| set.contains(black_box(&99_999)));
    println!("hash lookup at least 10x faster: {}", linear > hashed * 10);
}
```

```text
hash lookup at least 10x faster: true
```

Это грубая проверка порядка величины. Для надёжных бенчмарков используют крейты `criterion` или `divan`, а чтобы найти горячее место — профилировщик (`perf`, `cargo flamegraph`, VTune, Windows Performance Analyzer).

> ⚠️ Проверить: 

## Итераторы вместо индексов

```rust
fn indexed(values: &[u64]) -> u64 {
    let mut total = 0;
    for i in 0..values.len() {
        total += values[i]; // a bounds check unless the compiler removes it
    }
    total
}

fn iterated(values: &[u64]) -> u64 {
    values.iter().sum() // no indices, nothing to check
}

fn main() {
    let values: Vec<u64> = (1..=100).collect();
    println!("{} {}", indexed(&values), iterated(&values));
}
```

```text
5050 5050
```

Результаты одинаковы. Итератор не требует проверки границ; оптимизатор часто убирает её и в первом варианте, поэтому разницу нужно измерять, а не предполагать.

## Свой профиль

```toml
[profile.dist]
inherits = "release"
lto = true
codegen-units = 1
panic = "abort"
strip = true
```

```console
$ cargo run -q --profile dist
built
```

Результат лежит в `target/dist`. Настройки профилей берутся только из корневого `Cargo.toml` рабочего пространства.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
