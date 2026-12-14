---
title: "06 · Модули и крейты: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Модули и крейты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Модули, видимость и файлы.

## Модули и видимость

```rust
mod shop {
    pub mod cart {
        #[derive(Debug)]
        pub struct Item {
            pub name: String,
            price: u32, // private: only this module sees it
        }

        impl Item {
            pub fn new(name: &str, price: u32) -> Self {
                Self {
                    name: name.into(),
                    price: checked(price),
                }
            }

            pub fn price(&self) -> u32 {
                self.price
            }
        }

        fn checked(price: u32) -> u32 {
            price.max(1)
        }
    }
}

use shop::cart::Item;

fn main() {
    let item = Item::new("pen", 0);
    println!("{} {} {item:?}", item.name, item.price());
}
```

```text
pen 1 Item { name: "pen", price: 1 }
```

```rust
mod shop {
    pub struct Item {
        price: u32,
    }

    impl Item {
        pub fn new() -> Self {
            Item { price: 5 }
        }
    }
}

fn main() {
    let item = shop::Item::new();
    println!("{}", item.price);
}
```

```text
error[E0616]: field `price` of struct `Item` is private
  --> main.rs:15:25
   |
15 |     println!("{}", item.price);
   |                         ^^^^^ private field
```

Приватный элемент виден в своём модуле и во всех вложенных в него. У `pub struct` поля всё равно приватны, а варианты `pub enum` публичны.

## Раскладка по файлам

Пакет может содержать библиотеку (`src/lib.rs`) и программу (`src/main.rs`). Программа использует библиотеку по имени пакета.

`src/lib.rs`:

```rust
//! A tiny greeting library.

mod format; // src/format.rs
pub mod greet; // src/greet/mod.rs or src/greet.rs

pub use greet::hello; // re-export: callers write learn::hello
```

`src/format.rs`:

```rust
pub(crate) fn shout(text: &str) -> String {
    text.to_uppercase()
}
```

`src/greet.rs`:

```rust
pub mod polite; // src/greet/polite.rs

pub fn hello(name: &str) -> String {
    crate::format::shout(&format!("hello, {name}"))
}
```

`src/greet/polite.rs`:

```rust
pub fn hello(name: &str) -> String {
    format!("{}, if you please", super::hello(name))
}
```

`src/main.rs`:

```rust
use learn::greet::polite;

fn main() {
    println!("{}", learn::hello("Ann"));
    println!("{}", polite::hello("Bob"));
}
```

```console
$ cargo run -q
HELLO, ANN
HELLO, BOB, if you please
```

`crate::` — путь от корня крейта, `super::` — от родительского модуля, `self::` — от текущего. Файл, не объявленный через `mod`, не компилируется.

## Уровни видимости

```rust
mod outer {
    pub mod inner {
        pub(super) fn for_outer() -> &'static str {
            "visible in outer"
        }

        pub(crate) fn for_crate() -> &'static str {
            "visible in this crate"
        }
    }

    pub fn call() -> &'static str {
        inner::for_outer()
    }
}

fn main() {
    println!("{}", outer::call());
    println!("{}", outer::inner::for_crate());

    use std::collections::{BTreeMap as Map, BTreeSet};
    let m: Map<u8, u8> = Map::new();
    let s: BTreeSet<u8> = BTreeSet::new();
    println!("{} {}", m.len(), s.len());
}
```

```text
visible in outer
visible in this crate
0 0
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Пакеты и модули в Go](../../../golang/modules/06-packages-and-modules/overview.ru.md)
- [Модули и пакеты в Python](../../../python/modules/04-modules-and-packages/overview.ru.md)

## Источники

- [The Book: packages, crates and modules](https://doc.rust-lang.org/book/ch07-00-managing-growing-projects-with-packages-crates-and-modules.html)
- [Reference: visibility and privacy](https://doc.rust-lang.org/reference/visibility-and-privacy.html)
- [Cargo: specifying dependencies](https://doc.rust-lang.org/cargo/reference/specifying-dependencies.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [Cargo: workspaces](https://doc.rust-lang.org/cargo/reference/workspaces.html)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
