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
updated: 2026-12-24
---

# 06 · Модули и крейты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Программа из одного файла `main.rs` перестаёт быть удобной, когда растёт. Модуль показывает, как делить код на модули и файлы, управлять видимостью и подключать чужие библиотеки. В [модуле 02](../02-ownership-and-borrowing/basics.ru.md) и [модуле 03](../03-structs-enums-and-patterns/basics.ru.md) весь код умещался в одном файле, и вопроса «кто что видит» не возникало. К концу модуля читатель умеет:

- объявлять вложенные модули и открывать элементы через `pub`;
- раскладывать модули по файлам, использовать `crate::`, `super::` и `pub use`;
- выбирать уровень видимости: `pub`, `pub(crate)`, `pub(super)`;
- подключать внешний крейт через `cargo add` и читать `Cargo.toml` и `Cargo.lock`.

## Модель: здание с этажами и дверьми

**Модуль (`mod`)** — раздел кода со своим пространством имён: этаж здания. **Пакет (package)** — то, что описывает `Cargo.toml`; **крейт (crate)** — единица компиляции: библиотека (`src/lib.rs`) или исполняемый файл (`src/main.rs`). Всё, что не помечено `pub`, **приватно**: видно только в своём модуле и вложенных. Аналогия: комнаты по умолчанию заперты, а `pub` вешает табличку «вход свободен». `pub use` создаёт вторую дверь: «реэкспорт» выводит вложенное имя на удобное место. Зависимости — другие крейты, которые Cargo скачивает с crates.io (`cargo add`).

```mermaid
flowchart TB
  P["package learn: Cargo.toml"] --> L["lib.rs (crate learn)"]
  P --> B["main.rs (binary)"]
  L --> M1["mod format (private)"]
  L --> M2["pub mod greet"]
  M2 --> M3["pub mod polite"]
  B -->|"use learn::greet::polite"| M3
  P -->|"[dependencies]"| D["semver (crates.io)"]
```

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

## Сценарий: подключение внешнего крейта

Готовые библиотеки подключаются через `Cargo.toml`. Команда `cargo add semver` добавляет в раздел `[dependencies]` крейт для разбора версий (версия на момент проверки — 1.0.28), а `cargo` скачивает его с crates.io и записывает точные версии в `Cargo.lock`.

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[dependencies]
semver = "1.0.28"
```

`src/main.rs`:

```rust
use semver::{Version, VersionReq};

fn main() {
    let req = VersionReq::parse("^1.2").unwrap();
    for text in ["1.2.0", "1.9.3", "2.0.0", "1.1.9"] {
        let v = Version::parse(text).unwrap();
        println!("{text} matches ^1.2: {}", req.matches(&v));
    }
}
```

```text
1.2.0 matches ^1.2: true
1.9.3 matches ^1.2: true
2.0.0 matches ^1.2: false
1.1.9 matches ^1.2: false
```

### Разбор

- `semver = "1.0.28"` означает совместимые версии `^1.0.28`: Cargo может взять любую `1.x`, не ниже `1.0.28`, но не `2.0`. Конкретная выбранная версия фиксируется в `Cargo.lock`; для приложений его хранят в репозитории, для библиотек обычно нет.
- `use semver::{Version, VersionReq};` вводит имена из внешнего крейта: путь начинается с имени крейта, как `learn::hello` в примере выше начинался с имени собственного пакета.
- Правило `^1.2` пропускает `1.2.0` и `1.9.3`, но не `1.1.9` и не `2.0.0`: так же Cargo сам выбирает версии зависимостей.
- Выбор зависимости — решение с последствиями: смотрят число скачиваний, дату последнего релиза и открытые проблемы, а проверку на известные уязвимости выполняют `cargo audit` (в среде проверки он не запускался).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| скрыть детали реализации | приватные поля и функции | `pub` у всего |
| показать функцию соседям по крейту, но не наружу | `pub(crate)` | `pub` |
| удобный путь для пользователей библиотеки | `pub use` | заставлять писать длинный путь |
| общий код для нескольких бинарников | библиотека `lib.rs` и бинарники | копирование |
| несколько связанных пакетов | рабочее пространство (workspace) | отдельные репозитории с путями |
| готовая функциональность (разбор версий, JSON) | внешний крейт | своя реализация без причины |

Сравнение с аналогами: Видимость в Rust — по умолчанию приватная, как `internal` в [C#](../../../csharp/modules/01-dotnet-platform/overview.ru.md), а не по регистру буквы, как в [Go](../../../golang/modules/06-packages-and-modules/basics.ru.md). Файлы не подключаются автоматически: без `mod` файл не компилируется. Cargo соответствует `pip` и `venv` из [Python](../../../python/modules/04-modules-and-packages/overview.ru.md), но встроен и фиксирует версии в `Cargo.lock`. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что сообщит компилятор при `shop::Item { price: 1 }`, если поле `price` без `pub`?
2. Что делает строка `pub use greet::hello;` в `lib.rs`?
3. Какие версии допускает зависимость `semver = "1.0.28"`?

<details>
<summary>Ответы</summary>

1. Ошибку `E0451: field price of struct Item is private`: создать структуру литералом вне модуля нельзя, если у неё есть приватные поля; для этого дают публичную функцию `new`.
2. Реэкспортирует функцию: пользователи пишут `learn::hello` вместо `learn::greet::hello`, а внутреннюю структуру модулей можно менять.
3. Любую совместимую `1.x`, не ниже `1.0.28`, но не `2.0`; точную версию фиксирует `Cargo.lock`.

</details>

## Итоги

- Всё приватно по умолчанию; `pub` открывает элемент, а поля `pub struct` остаются приватными, пока не помечены.
- Пакет содержит библиотеку (`lib.rs`) и бинарники (`main.rs`); модуль в файле подключают строкой `mod имя;`, иначе файл не компилируется.
- Пути: `crate::` от корня, `super::` от родителя, `self::` от текущего; `use` вводит короткие имена, `pub use` реэкспортирует.
- Уровни видимости: `pub`, `pub(crate)`, `pub(super)`.
- `cargo add` добавляет зависимость в `Cargo.toml`, `Cargo.lock` фиксирует точные версии.

**Дальше:** как проверять, что код работает, — модульные и интеграционные тесты, `cargo test` — в [модуле 07](../07-testing/basics.ru.md).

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
