---
title: "11 · Без стандартной библиотеки: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Без стандартной библиотеки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../08-os-interfaces/overview.ru.md), [аллокаторы](../07-allocators/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Весы на складе передают записи в том же виде, в каком их хранит сервер. Хочется один код разбора на обоих. Но в весах нет операционной системы, а значит, и `std`. К концу модуля читатель умеет:

- сказать, что есть в `core`, `alloc` и `std`;
- сделать библиотеку, которая собирается для любого устройства;
- проверить это в CI.

## Модель: три этажа

```mermaid
flowchart TB
  S["std: файлы, сеть, потоки, время, HashMap"] --> A["alloc: Box, Vec, String, Arc, format!"]
  A --> C["core: типы, срезы, итераторы, Option, fmt, атомики"]
  S -.->|"нужна"| O["операционная система"]
  A -.->|"нужен"| G["аллокатор"]
```

`std` просто выставляет наружу содержимое нижних этажей: `std::mem::swap` и `core::mem::swap` — одна и та же функция.

## Библиотека для любого устройства

Возможность `std` включена по умолчанию, её можно отключить:

```toml
[package]
name = "record"
version = "0.1.0"
edition = "2024"

[features]
default = ["std"]
std = []
```

```rust
//! Records of the store. Works on a server and on a scale with 64 KB of memory.
#![cfg_attr(not(feature = "std"), no_std)]

extern crate alloc; // String and Vec without std

use alloc::{string::String, vec::Vec};
use core::fmt;

#[derive(Debug, PartialEq)]
pub enum Error {
    TooShort,
    NotText,
}

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(match self {
            Error::TooShort => "the record is cut off",
            Error::NotText => "the name is not text",
        })
    }
}

impl core::error::Error for Error {} // moved from std to core

/// One byte of length, the name, two bytes of count. No memory from the heap.
pub fn parse(bytes: &[u8]) -> Result<(&str, u16), Error> {
    let (&len, rest) = bytes.split_first().ok_or(Error::TooShort)?;
    let (name, rest) = rest.split_at_checked(len.into()).ok_or(Error::TooShort)?;
    let count = rest.first_chunk().ok_or(Error::TooShort)?;
    Ok((core::str::from_utf8(name).map_err(|_| Error::NotText)?, u16::from_le_bytes(*count)))
}

pub fn encode(name: &str, count: u16) -> Option<Vec<u8>> {
    let mut out = Vec::with_capacity(name.len() + 3);
    out.push(u8::try_from(name.len()).ok()?);
    out.extend(name.bytes());
    out.extend(count.to_le_bytes());
    Some(out)
}

#[cfg(feature = "std")]
pub fn load(path: &std::path::Path) -> std::io::Result<String> {
    std::fs::read_to_string(path)
}

pub fn label(name: &str, count: u16) -> String {
    alloc::format!("{name}: {count}")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn there_and_back() {
        let bytes = encode("sencha", 5).unwrap();
        assert_eq!(parse(&bytes), Ok(("sencha", 5)));
        assert_eq!(parse(&bytes[..4]), Err(Error::TooShort));
    }
}
```

- `cfg_attr(not(feature = "std"), no_std)` — без возможности `std` библиотека не увидит стандартную.
- `extern crate alloc` — попросить средний этаж. В `core` его имена не входят.
- `parse` не просит память: возвращает ссылку внутрь входных байтов. Такая функция годится даже там, где кучи нет.
- `load` с файлами есть только при `std`.
- `core::error::Error` — с Rust 1.81; раньше был только в `std`.

```bash
cargo test -q
cargo build -q --no-default-features --target thumbv7m-none-eabi && echo "built for a controller without an OS"
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

running 0 tests

test result: ok. 0 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s

built for a controller without an OS
```

Тесты идут на обычной машине, а сборка для `thumbv7m-none-eabi` доказывает, что `std` не просочилась.

## Если забыть

```bash
cargo build -q --target thumbv7m-none-eabi 2>&1 | head -4
```

```text
error[E0463]: can't find crate for `std`
  |
  = note: the `thumbv7m-none-eabi` target may not support the standard library
  = note: `std` is required by `record` because it does not declare `#![no_std]`
```

Цель `thumbv7m-none-eabi` — процессор Cortex-M3 **без** ОС (`none`), стандартной библиотеки для неё нет. Сборка на своей машине этой ошибки не покажет: там `std` есть всегда. Поэтому в CI собирают и для такой цели.

Чаще всего `std` приносит **зависимость**: у каждой нужен `default-features = false`.

## Когда использовать

| Чего нет в `core` и `alloc` | Чем заменить |
|---|---|
| `HashMap` | `BTreeMap`, crate `hashbrown` |
| `println!` | `core::fmt::Write` и своё устройство |
| `Instant`, `SystemTime` | время передаёт вызывающий |
| `Mutex` | `critical-section`, `spin` |
| `thread` | прерывания, embassy |
| `f32::sin`, `powf` | crate `libm` |

**Не подходит:** `no_std` ради самого слова. Если библиотека открывает файлы, разделите её: разбор отдельно, файлы отдельно.

## Попробуйте сами

<details>
<summary>Уберите `extern crate alloc`.</summary>


`use alloc::…` не найдёт crate: `alloc` не подключается сам.


</details>

<details>
<summary>Почему `parse` возвращает `&str`, а не `String`?</summary>


Чтобы работать без кучи. Кому нужно владеть, вызовет `to_owned()`.


</details>

## Ошибки новичка

- ❌ Возможность `no_std` → ✅ возможность `std`: возможности должны только добавлять.
- ❌ Проверять только на своей машине → ✅ сборка для цели `none`.
- ❌ `use std::fmt` по привычке → ✅ `core::fmt`; поможет `clippy::std_instead_of_core`.

## Итоги

- `core` ⊂ `alloc` ⊂ `std`.
- Библиотеке хватает `no_std` и возможности `std`.
- Сборка для `*-none-*` — честная проверка.

**Дальше:** на этом трек заканчивается. Тот же `no_std` на настоящем контроллере — в треке [Rust для встраиваемых систем](../../../rust-embedded/overview.ru.md).

## Связанные материалы

- [Аллокаторы](../07-allocators/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Rust для встраиваемых систем](../../../rust-embedded/overview.ru.md)
- [Ассемблер и вызовы](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [core](https://doc.rust-lang.org/core/)
- [alloc](https://doc.rust-lang.org/alloc/)
- [The Embedded Rust Book: no_std](https://docs.rust-embedded.org/book/intro/no-std.html)
