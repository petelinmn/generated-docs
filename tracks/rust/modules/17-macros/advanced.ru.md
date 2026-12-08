---
title: "17 · Макросы: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-08
---

# 17 · Макросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Выражение вычисляется при каждой подстановке

```rust
macro_rules! max {
    ($a:expr, $b:expr) => {
        if $a > $b { $a } else { $b }
    };
}

macro_rules! max_once {
    ($a:expr, $b:expr) => {
        match ($a, $b) {
            (a, b) => {
                if a > b {
                    a
                } else {
                    b
                }
            }
        }
    };
}

fn main() {
    let mut calls = 0;
    let mut next = || {
        calls += 1;
        calls * 10
    };
    println!("{}", max!(next(), 5));
    println!("{}", max_once!(next(), 5));
}
```

```text
20
30
```

Первый вывод — 20, а не 10: `next()` подставлен и вызван дважды. `match` вычисляет аргументы по одному разу. При этом приоритет операций не ломается:

```rust
macro_rules! square {
    ($x:expr) => {
        $x * $x
    };
}

fn main() {
    // The fragment stays one expression: this is not 1 + 2 * 1 + 2.
    println!("{}", square!(1 + 2));
}
```

```text
9
```

## Гигиена

```rust
macro_rules! declare {
    () => {
        let hidden = 1;
    };
}

fn main() {
    declare!();
    println!("{hidden}");
}
```

```text
error[E0425]: cannot find value `hidden` in this scope
 --> main.rs:9:16
  |
1 | macro_rules! declare {
...
9 |     println!("{hidden}");
  |                ^^^^^^ not found in this scope
  |
help: an identifier with the same name is defined here, but is not accessible due to macro hygiene
 --> main.rs:3:13
  |
3 |         let hidden = 1;
  |             ^^^^^^
...
8 |     declare!();
  |     ---------- in this macro invocation
```

```rust
macro_rules! swap {
    ($a:ident, $b:ident) => {
        let tmp = $a; // does not clash with the caller's `tmp`
        $a = $b;
        $b = tmp;
    };
}

macro_rules! bind {
    ($name:ident, $value:expr) => {
        let $name = $value; // the caller supplied the name, so it is visible
    };
}

fn main() {
    let mut tmp = 1;
    let mut other = 2;
    swap!(tmp, other);
    println!("{tmp} {other}");

    bind!(answer, 42);
    println!("{answer}");
}
```

```text
2 1
42
```

Гигиена распространяется на локальные переменные и метки, но не на имена элементов: структура или функция, объявленная макросом, видна вызывающему.

## Рекурсия и внутренние правила

```rust
macro_rules! count {
    () => { 0usize };
    ($head:tt $($tail:tt)*) => { 1usize + count!($($tail)*) };
}

macro_rules! calc {
    // internal rules, marked by a prefix the caller will not type by accident
    (@step $acc:expr;) => { $acc };
    (@step $acc:expr; add $n:literal $($rest:tt)*) => { calc!(@step $acc + $n; $($rest)*) };
    (@step $acc:expr; mul $n:literal $($rest:tt)*) => { calc!(@step $acc * $n; $($rest)*) };
    ($($program:tt)*) => { calc!(@step 0; $($program)*) };
}

const N: usize = count!(a b c d); // evaluated at compile time

fn main() {
    println!("{N}");
    println!("{}", calc!(add 2 mul 10 add 1));
}
```

```text
4
21
```

## Что может следовать за фрагментом

```rust
macro_rules! pair {
    ($a:expr then $b:expr) => {
        ($a, $b)
    };
}

fn main() {}
```

```text
error: `$a:expr` is followed by `then`, which is not allowed for `expr` fragments
 --> main.rs:2:14
  |
2 |     ($a:expr then $b:expr) => {
  |              ^^^^ not allowed after `expr` fragments
  |
  = note: allowed there are: `=>`, `,` or `;`
```

## Порядок объявления и экспорт

В пределах крейта `macro_rules!` виден только после объявления:

```rust
fn main() {
    println!("{}", answer!());
}

macro_rules! answer {
    () => {
        42
    };
}
```

```text
error: cannot find macro `answer` in this scope
 --> main.rs:2:20
  |
2 |     println!("{}", answer!());
  |                    ^^^^^^ consider moving the definition of `answer` before this call
  |
note: a macro with the same name exists, but it appears later
 --> main.rs:5:14
  |
5 | macro_rules! answer {
  |              ^^^^^^
```

Для использования из других крейтов макрос помечают `#[macro_export]`, а на свои элементы внутри него ссылаются через `$crate::`.

## Проверки и встроенные макросы

```rust
macro_rules! port {
    (0) => {
        compile_error!("port 0 is reserved")
    };
    ($n:literal) => {
        $n as u16
    };
}

fn main() {
    let _ok = port!(80);
    let _bad = port!(0);
}
```

```text
error: port 0 is reserved
  --> main.rs:3:9
   |
 1 | macro_rules! port {
 2 |     (0) => {
 3 |         compile_error!("port 0 is reserved")
   |         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
...
12 |     let _bad = port!(0);
   |                -------- in this macro invocation
```

```rust
fn main() {
    println!("{}", stringify!(a + b * 2));
    println!("{}", concat!("v", 1, '.', 5));
    println!("{}:{}", file!(), line!());
    println!("{}", matches!(Some(3), Some(1..=5)));
    println!("{}", cfg!(target_pointer_width = "64"));
    println!("{:?}", option_env!("SURELY_NOT_SET"));
}
```

```text
a + b * 2
v1.5
main.rs:4
true
true
None
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Рефлексия и source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
