---
title: "06 · Модули и крейты: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Модули и крейты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Зависимости

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[dependencies]
serde_json = "=1.0.157"
```

`src/main.rs`:

```rust
fn main() {
    println!("{}", serde_json::json!({ "ok": true }));
}
```

```console
$ cargo run -q
{"ok":true}
$ cargo tree
learn v0.1.0 (.)
└── serde_json v1.0.157
    ├── itoa v1.0.19
    ├── memchr v2.8.4
    ├── serde_core v1.0.229
    └── zmij v1.0.23
```

| Запись | Допустимые версии |
|---|---|
| `"1.2.3"` | `>=1.2.3, <2.0.0` |
| `"0.2.3"` | `>=0.2.3, <0.3.0` |
| `"=1.2.3"` | только эта |
| `"~1.2.3"` | `>=1.2.3, <1.3.0` |

`cargo add имя` добавляет зависимость, `cargo update` обновляет `Cargo.lock` в пределах ограничений. Кроме `[dependencies]` есть `[dev-dependencies]` (тесты и примеры) и `[build-dependencies]` (скрипт сборки).

> ⚠️ Проверить: 

## Features

`Cargo.toml`:

```toml
[package]
name = "learn"
version = "0.1.0"
edition = "2024"

[features]
default = []
loud = []
```

`src/main.rs`:

```rust
fn greeting() -> &'static str {
    if cfg!(feature = "loud") {
        "HELLO"
    } else {
        "hello"
    }
}

#[cfg(feature = "loud")]
fn extra() {
    println!("this function exists only with the feature");
}

fn main() {
    println!("{}", greeting());
    #[cfg(feature = "loud")]
    extra();
}
```

```console
$ cargo run -q
hello
$ cargo run -q --features loud
HELLO
this function exists only with the feature
```

Features объединяются: если один крейт в графе включил возможность, она включена для всех. Поэтому они должны только добавлять, а не менять поведение.

## Workspace

`Cargo.toml`:

```toml
[workspace]
members = ["app", "core"]
resolver = "3"

[workspace.package]
edition = "2024"
```

`core/Cargo.toml`:

```toml
[package]
name = "core-logic"
version = "0.1.0"
edition.workspace = true
```

`core/src/lib.rs`:

```rust
pub fn total(prices: &[u32]) -> u32 {
    prices.iter().sum()
}
```

`app/Cargo.toml`:

```toml
[package]
name = "app"
version = "0.1.0"
edition.workspace = true

[dependencies]
core-logic = { path = "../core" }
```

`app/src/main.rs`:

```rust
fn main() {
    println!("{}", core_logic::total(&[2, 3]));
}
```

```console
$ cargo run -q -p app
5
```

У workspace один `Cargo.lock` и общий каталог `target`. `cargo test --workspace` проверяет все крейты.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
