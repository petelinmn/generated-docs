---
title: "01 · Основы и Cargo: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 01 · Основы и Cargo: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первый проект, переменные, типы и управление потоком.

## Cargo

`cargo new learn` создаёт пакет: `Cargo.toml` с описанием и `src/main.rs` с кодом.

`src/main.rs`:

```rust
fn main() {
    println!("Hello, Rust!");
}
```

```console
$ cargo run -q
Hello, Rust!
$ cargo build
    Finished `dev` profile [unoptimized + debuginfo] target(s) in 0.02s
$ cargo build --release
    Finished `release` profile [optimized] target(s) in 0.31s
```

| Команда | Действие |
|---|---|
| `cargo run` | собрать и запустить |
| `cargo build` | собрать в `target/debug` |
| `cargo build --release` | оптимизированная сборка в `target/release` |
| `cargo check` | только проверить, быстрее сборки |
| `cargo test` | запустить тесты |

## Переменные

```rust
const MAX_RETRIES: u32 = 3;

fn main() {
    let count = 1; // immutable
    let mut total = 10;
    total += count;

    let input = "42";
    let input: i32 = input.parse().expect("not a number"); // shadowing: a new variable
    println!("{total} {input} {MAX_RETRIES}");
}
```

```text
11 42 3
```

```rust
fn main() {
    let x = 1;
    println!("{x}");
    x = 2;
    println!("{x}");
}
```

```text
error[E0384]: cannot assign twice to immutable variable `x`
 --> main.rs:4:5
  |
2 |     let x = 1;
  |         - first assignment to `x`
3 |     println!("{x}");
4 |     x = 2;
  |     ^^^^^ cannot assign twice to immutable variable
  |
help: consider making this binding mutable
  |
2 |     let mut x = 1;
  |         +++
```

Затенение (shadowing) создаёт новую переменную, возможно другого типа, а `mut` меняет значение той же.

## Типы

```rust
fn main() {
    let small: u8 = 255;
    let big = 1_000_000_i64;
    let ratio = 0.5; // f64 by default
    let letter = 'é'; // a Unicode scalar value, 4 bytes
    let pair: (i32, &str) = (7, "seven");
    let (number, name) = pair;
    let days = [1, 2, 3]; // a fixed-size array

    println!(
        "{small} {big} {ratio} {letter} {number} {name} {days:?} {}",
        days.len()
    );
    println!("{} {} {}", i32::MIN, i32::MAX, size_of::<char>());
}
```

```text
255 1000000 0.5 é 7 seven [1, 2, 3] 3
-2147483648 2147483647 4
```

Смешивать числовые типы нельзя:

```rust
fn main() {
    let a: i32 = 1;
    let b: i64 = 2;
    println!("{}", a + b);
}
```

```text
error[E0308]: mismatched types
 --> main.rs:4:24
  |
4 |     println!("{}", a + b);
  |                        ^ expected `i32`, found `i64`
```

```rust
fn main() {
    let a: i32 = 300;
    println!("{}", i64::from(a)); // lossless
    println!("{}", a as u8); // truncates
    println!("{:?}", u8::try_from(a)); // checked
    println!("{} {}", -1.9_f64 as i32, 1e20_f64 as i32);
}
```

```text
300
44
Err(TryFromIntError(PosOverflow))
-1 2147483647
```

`From` — только преобразования без потерь, `TryFrom` возвращает ошибку, `as` молча обрезает (а для вещественных в целые — насыщает до границ).

## Функции и выражения

```rust
fn square(x: i32) -> i32 {
    x * x // no semicolon: this is the return value
}

fn main() {
    let size = if square(5) > 20 { "big" } else { "small" };
    let block = {
        let a = 2;
        a * 10
    };
    println!("{size} {block}");
}
```

```text
big 20
```

Точка с запятой превращает выражение в оператор без значения:

```rust
fn square(x: i32) -> i32 {
    x * x;
}

fn main() {
    println!("{}", square(2));
}
```

```text
error[E0308]: mismatched types
 --> main.rs:1:22
  |
1 | fn square(x: i32) -> i32 {
  |    ------            ^^^ expected `i32`, found `()`
  |    |
  |    implicitly returns `()` as its body has no tail or `return` expression
2 |     x * x;
  |          - help: remove this semicolon to return this value
```

## Циклы

```rust
fn main() {
    for i in 0..3 {
        print!("{i} ");
    }
    for i in (1..=3).rev() {
        print!("{i} ");
    }
    println!();

    let mut n = 0;
    let first = loop {
        n += 7;
        if n % 5 == 0 {
            break n; // loop can produce a value
        }
    };
    println!("{first}");

    'outer: for a in 1..10 {
        for b in 1..10 {
            if a * b == 12 {
                println!("{a} * {b}");
                break 'outer;
            }
        }
    }

    let mut left = 3;
    while left > 0 {
        left -= 1;
    }
    println!("{left}");
}
```

```text
0 1 2 3 2 1 
35
2 * 6
0
```

## match

```rust
fn describe(n: i32) -> &'static str {
    match n {
        0 => "zero",
        1 | 2 => "small",
        3..=9 => "medium",
        x if x < 0 => "negative",
        _ => "large",
    }
}

fn main() {
    for n in [0, 2, 5, -4, 100] {
        print!("{} ", describe(n));
    }
    println!();
}
```

```text
zero small medium negative large 
```

Ветви проверяются сверху вниз. Если убрать `_`, программа не скомпилируется: случаи покрыты не все.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [The Book: common programming concepts](https://doc.rust-lang.org/book/ch03-00-common-programming-concepts.html)
- [Reference: numeric types](https://doc.rust-lang.org/reference/types/numeric.html)
- [Reference: type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)
- [std::fmt](https://doc.rust-lang.org/std/fmt/)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Edition Guide](https://doc.rust-lang.org/edition-guide/)
