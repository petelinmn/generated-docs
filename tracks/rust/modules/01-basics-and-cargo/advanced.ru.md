---
title: "01 · Основы и Cargo: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 01 · Основы и Cargo: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Переполнение

В отладочной сборке переполнение вызывает панику:

```rust
use std::hint::black_box;

fn main() {
    let x: u8 = black_box(255); // hide the value from the compiler
    println!("{}", x + 1);
}
```

```text

thread 'main' panicked at main.rs:5:20:
attempt to add with overflow
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

С оптимизацией (`-O`; в Cargo — профиль `release`) проверки по умолчанию выключены, и значение переносится по модулю:

```rust
use std::hint::black_box;

fn main() {
    let x: u8 = black_box(255);
    println!("{}", x + 1);
}
```

```text
0
```

Если поведение важно, выразите намерение явно:

```rust
fn main() {
    let x: u8 = 255;
    println!("{:?}", x.checked_add(1));
    println!("{}", x.wrapping_add(1));
    println!("{}", x.saturating_add(1));
    println!("{:?}", x.overflowing_add(1));
}
```

```text
None
0
255
(0, true)
```

Проверки можно оставить и в release: `overflow-checks = true` в профиле `Cargo.toml`.

> ⚠️ Проверить: 

## Вещественные числа и деление

```rust
fn main() {
    let sum = 0.1 + 0.2;
    println!("{sum} {}", sum == 0.3);
    println!("{}", (sum - 0.3_f64).abs() < 1e-9);
    let nan = f64::NAN;
    println!("{} {} {}", nan == nan, nan.is_nan(), 1.0 / 0.0);
    println!("{} {}", 7 / -2, 7 % -2);
}
```

```text
0.30000000000000004 false
true
false true inf
-3 1
```

Целочисленное деление округляет к нулю, а остаток имеет знак делимого. Деление целого на ноль — паника.

## Форматирование

```rust
fn main() {
    let name = "Ann";
    let price = 1234.5;
    println!("[{name:>6}] [{name:<6}] [{name:^6}]");
    println!("{price:.2} {:08.3} {:+}", 3.5, 5);
    println!("{:x} {:#X} {:#b}", 255, 255, 5);
    println!("{:?}", (name, [1, 2]));
    println!("{{literal braces}} {n}", n = 3);
}
```

```text
[   Ann] [Ann   ] [ Ann  ]
1234.50 0003.500 +5
ff 0xFF 0b101
("Ann", [1, 2])
{literal braces} 3
```

`{}` требует трейт `Display`, `{:?}` — `Debug`; `{:#?}` печатает с отступами.

## const и static

`const` — значение, подставляемое в каждое место использования; тип обязателен, вычисляется при компиляции. `static` — один объект с постоянным адресом на всё время программы. Изменяемый `static mut` требует `unsafe` и почти никогда не нужен: есть атомики и `Mutex`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
