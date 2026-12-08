---
title: "20 · Проектирование и идиомы: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 20 · Проектирование и идиомы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Освобождение через Drop

```rust
use std::cell::RefCell;

struct Span<'a> {
    log: &'a RefCell<Vec<String>>,
    name: &'static str,
}

impl<'a> Span<'a> {
    fn enter(log: &'a RefCell<Vec<String>>, name: &'static str) -> Self {
        log.borrow_mut().push(format!("enter {name}"));
        Span { log, name }
    }
}

impl Drop for Span<'_> {
    fn drop(&mut self) {
        self.log.borrow_mut().push(format!("leave {}", self.name));
    }
}

fn work(log: &RefCell<Vec<String>>, input: &str) -> Option<u32> {
    let _span = Span::enter(log, "work");
    let number = input.parse().ok()?; // the early return still runs Drop
    Some(number)
}

fn main() {
    let log = RefCell::new(Vec::new());
    println!("{:?}", work(&log, "x"));
    println!("{:?}", log.borrow());
}
```

```text
None
["enter work", "leave work"]
```

`let _ = Span::enter(…)` уничтожил бы охранника сразу; нужно имя, например `_span`.

## Смена состояния без клонирования

```rust
#[derive(Debug, Default)]
enum Document {
    Draft(String),
    Published(String),
    #[default]
    Empty,
}

impl Document {
    fn publish(&mut self) {
        // Move the text to the new state without cloning it.
        *self = match std::mem::take(self) {
            Document::Draft(text) => Document::Published(text),
            other => other,
        };
    }
}

fn main() {
    let mut document = Document::Draft("hello".into());
    document.publish();
    println!("{document:?}");
}
```

```text
Published("hello")
```

## Ошибки библиотеки

```rust
use std::error::Error;
use std::fmt;
use std::num::ParseIntError;

#[derive(Debug)]
#[non_exhaustive]
pub enum ConfigError {
    Missing { key: String },
    BadNumber { key: String, source: ParseIntError },
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            ConfigError::Missing { key } => write!(f, "missing key {key}"),
            ConfigError::BadNumber { key, .. } => write!(f, "{key} is not a number"),
        }
    }
}

impl Error for ConfigError {
    fn source(&self) -> Option<&(dyn Error + 'static)> {
        match self {
            ConfigError::BadNumber { source, .. } => Some(source),
            _ => None,
        }
    }
}

fn port(value: Option<&str>) -> Result<u16, ConfigError> {
    let key = || "port".to_string();
    value
        .ok_or_else(|| ConfigError::Missing { key: key() })?
        .parse()
        .map_err(|source| ConfigError::BadNumber { key: key(), source })
}

fn main() {
    for input in [None, Some("web"), Some("80")] {
        match port(input) {
            Ok(port) => println!("{port}"),
            Err(e) => match e.source() {
                Some(cause) => println!("{e}: {cause}"),
                None => println!("{e}"),
            },
        }
    }
}
```

```text
missing key port
port is not a number: invalid digit found in string
80
```

Библиотека даёт типизированную ошибку, приложение часто сводит всё к `anyhow`. Сообщение не повторяет причину: её достают через `source`.

## Изменение, ломающее пользователей

Здесь библиотека и программа — два крейта одного пакета.

`src/lib.rs`:

```rust
// Version 2 of the library: `Pending` was added.
pub enum Status {
    Done,
    Failed,
    Pending,
}
```

`src/main.rs`:

```rust
use learn::Status;

// Written against version 1.
fn label(status: Status) -> &'static str {
    match status {
        Status::Done => "done",
        Status::Failed => "failed",
    }
}

fn main() {
    println!("{}", label(Status::Done));
}
```

```console
$ cargo build -q
error[E0004]: non-exhaustive patterns: `Status::Pending` not covered
  |
5 |     match status {
  |           ^^^^^^ pattern `Status::Pending` not covered
  |
note: `Status` defined here
  |
2 | pub enum Status {
  | ^^^^^^^^^^^^^^^
...
5 |     Pending,
  |     ------- not covered
  = note: the matched value is of type `Status`
help: ensure that all possible cases are being handled by adding a match arm with a wildcard pattern or an explicit pattern as shown
  |
7 ~         Status::Failed => "failed",
8 ~         Status::Pending => todo!(),
  |

For more information about this error, try `rustc --explain E0004`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

`#[non_exhaustive]` заранее требует от внешнего кода ветвь по умолчанию:

`src/lib.rs`:

```rust
#[non_exhaustive]
pub enum Status {
    Done,
    Failed,
}
```

`src/main.rs`:

```rust
use learn::Status;

fn label(status: Status) -> &'static str {
    match status {
        Status::Done => "done",
        Status::Failed => "failed",
    }
}

fn main() {
    println!("{}", label(Status::Done));
}
```

```console
$ cargo build -q
error[E0004]: non-exhaustive patterns: `_` not covered
  |
4 |     match status {
  |           ^^^^^^ pattern `_` not covered
  |
note: `Status` defined here
  |
2 | pub enum Status {
  | ^^^^^^^^^^^^^^^
  = note: the matched value is of type `Status`
  = note: `Status` is marked as non-exhaustive, so a wildcard `_` is necessary to match exhaustively
help: ensure that all possible cases are being handled by adding a match arm with a wildcard pattern or an explicit pattern as shown
  |
6 ~         Status::Failed => "failed",
7 ~         _ => todo!(),
  |

For more information about this error, try `rustc --explain E0004`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

## Не терять возвращаемое

```rust
#[must_use = "the new total is returned, nothing is changed in place"]
fn add(total: u32, value: u32) -> u32 {
    total + value
}

fn main() {
    let total = 1;
    add(total, 2);
    println!("{total}");
}
```

```text
warning: unused return value of `add` that must be used
 --> main.rs:8:5
  |
8 |     add(total, 2);
  |     ^^^^^^^^^^^^^
  |
  = note: the new total is returned, nothing is changed in place
  = note: `#[warn(unused_must_use)]` (part of `#[warn(unused)]`) on by default
help: use `let _ = ...` to ignore the resulting value
  |
8 |     let _ = add(total, 2);
  |     +++++++

warning: 1 warning emitted
1
```

## Расширяющие трейты

```rust
trait WordCount {
    fn word_count(&self) -> usize;
}

impl WordCount for str {
    fn word_count(&self) -> usize {
        self.split_whitespace().count()
    }
}

fn main() {
    println!("{}", "an extension trait".word_count());
}
```

```text
3
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [16 · Продвинутая система типов](../../modules/16-advanced-types/overview.ru.md)
- [Проектирование и идиомы в Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Rust API Guidelines](https://rust-lang.github.io/api-guidelines/checklist.html)
- [Cargo: SemVer compatibility](https://doc.rust-lang.org/cargo/reference/semver.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [std::convert](https://doc.rust-lang.org/std/convert/)
- [Clippy lints](https://rust-lang.github.io/rust-clippy/stable/index.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html)
