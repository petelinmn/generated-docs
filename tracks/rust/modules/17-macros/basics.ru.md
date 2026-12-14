---
title: "17 · Макросы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-08
---

# 17 · Макросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первые декларативные макросы.

## Правила и ветви

```rust
macro_rules! greet {
    () => {
        println!("hello")
    };
    ($name:expr) => {
        println!("hello, {}", $name)
    };
    (twice $name:expr) => {
        greet!($name);
        greet!($name);
    };
}

fn main() {
    greet!();
    greet!("Ann");
    greet!(twice "Bob");
}
```

```text
hello
hello, Ann
hello, Bob
hello, Bob
```

Ветви проверяются сверху вниз, срабатывает первая подошедшая. Восклицательный знак при вызове отличает макрос от функции.

## Повторения

```rust
use std::collections::BTreeMap;

macro_rules! map {
    ($($key:expr => $value:expr),* $(,)?) => {{
        let mut map = BTreeMap::new();
        $( map.insert($key, $value); )*
        map
    }};
}

fn main() {
    let ages = map! {
        "ann" => 30,
        "bob" => 25, // the trailing comma is accepted
    };
    println!("{ages:?}");
}
```

```text
{"ann": 30, "bob": 25}
```

`*` — ноль или больше, `+` — один или больше, `?` — ноль или один.

## Генерация элементов

```rust
macro_rules! ids {
    ($($name:ident),+) => {
        $(
            #[derive(Debug, Clone, Copy, PartialEq)]
            pub struct $name(pub u64);

            impl $name {
                pub const KIND: &'static str = stringify!($name);
            }
        )+
    };
}

ids!(UserId, OrderId);

fn main() {
    println!("{:?} {}", UserId(1), UserId::KIND);
    println!("{:?} {}", OrderId(2), OrderId::KIND);
}
```

```text
UserId(1) UserId
OrderId(2) OrderId
```

## Типы фрагментов

Спецификатор после двоеточия говорит, что должно стоять на этом месте. Несовпадение — ошибка компиляции:

```rust
macro_rules! square {
    ($x:literal) => {
        $x * $x
    };
}

fn main() {
    let n = 3;
    square!(n);
}
```

```text
error: no rules expected `n`
 --> main.rs:9:13
  |
1 | macro_rules! square {
  | ------------------- when calling this macro
...
9 |     square!(n);
  |             ^ no rules expected this token in macro call
  |
note: while trying to match meta-variable `$x:literal`
 --> main.rs:2:6
  |
2 |     ($x:literal) => {
  |      ^^^^^^^^^^
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
