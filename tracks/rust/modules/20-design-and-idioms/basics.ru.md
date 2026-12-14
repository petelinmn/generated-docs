---
title: "20 · Проектирование и идиомы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 20 · Проектирование и идиомы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Сигнатуры, преобразования и конструирование.

## Параметры функций

```rust
use std::path::Path;

// Borrow the most general form: &str accepts String, &[T] accepts Vec<T>.
fn initials(name: &str) -> String {
    name.split_whitespace()
        .filter_map(|w| w.chars().next())
        .collect()
}

fn extension(path: impl AsRef<Path>) -> Option<String> {
    let ext = path.as_ref().extension()?;
    Some(ext.to_string_lossy().into_owned())
}

struct User {
    name: String,
}

impl User {
    // The value is stored, so take ownership; the caller decides whether to clone.
    fn new(name: impl Into<String>) -> Self {
        User { name: name.into() }
    }
}

fn main() {
    let owned = String::from("Ada Lovelace");
    println!("{} {}", initials(&owned), initials("Alan Turing"));
    println!("{:?} {:?}", extension("a.txt"), extension(Path::new("b")));
    println!("{}", User::new(owned).name);
}
```

```text
AL AT
Some("txt") None
Ada Lovelace
```

Не берите `&String` и `&Vec<T>`: они уже, чем `&str` и `&[T]`, и ничего не дают.

## Стандартные преобразования

```rust
use std::fmt;
use std::str::FromStr;

#[derive(Debug)]
struct Version(u16, u16);

#[derive(Debug)]
struct BadVersion;

impl FromStr for Version {
    type Err = BadVersion;

    fn from_str(s: &str) -> Result<Self, BadVersion> {
        let (a, b) = s.split_once('.').ok_or(BadVersion)?;
        let number = |t: &str| t.parse().map_err(|_| BadVersion);
        Ok(Version(number(a)?, number(b)?))
    }
}

impl fmt::Display for Version {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}.{}", self.0, self.1)
    }
}

impl From<(u16, u16)> for Version {
    fn from((a, b): (u16, u16)) -> Self {
        Version(a, b)
    }
}

fn main() {
    let parsed: Version = "1.5".parse().unwrap();
    let built: Version = (2, 0).into(); // `into` comes free with `From`
    println!("{parsed} {built} {}", built.to_string()); // `to_string` with `Display`
    println!("{:?}", "x.y".parse::<Version>());
    println!("{:?}", u8::try_from(300u32).is_err());
}
```

```text
1.5 2.0 2.0
Err(BadVersion)
true
```

## Builder

```rust
#[derive(Debug)]
struct Server {
    host: String,
    port: u16,
    workers: usize,
}

struct ServerBuilder {
    host: String,
    port: u16,
    workers: usize,
}

impl Server {
    // Required values go here, optional ones become methods.
    fn builder(host: impl Into<String>) -> ServerBuilder {
        ServerBuilder {
            host: host.into(),
            port: 80,
            workers: 4,
        }
    }
}

impl ServerBuilder {
    fn port(mut self, port: u16) -> Self {
        self.port = port;
        self
    }

    fn workers(mut self, workers: usize) -> Self {
        self.workers = workers;
        self
    }

    fn build(self) -> Result<Server, String> {
        if self.workers == 0 {
            return Err("workers must be positive".into());
        }
        Ok(Server {
            host: self.host,
            port: self.port,
            workers: self.workers,
        })
    }
}

fn main() {
    println!("{:?}", Server::builder("localhost").port(8000).build());
    println!("{:?}", Server::builder("localhost").workers(0).build());
}
```

```text
Ok(Server { host: "localhost", port: 8000, workers: 4 })
Err("workers must be positive")
```

## Default

```rust
#[derive(Debug, Default)]
struct Options {
    verbose: bool,
    retries: u32,
    tags: Vec<String>,
}

fn main() {
    // Enough for plain data with public fields and no invariants.
    let options = Options {
        retries: 3,
        ..Default::default()
    };
    println!("{options:?}");
}
```

```text
Options { verbose: false, retries: 3, tags: [] }
```

## Инварианты

```rust
mod domain {
    pub struct Percent(u8);

    impl Percent {
        pub fn new(value: u8) -> Option<Self> {
            (value <= 100).then_some(Percent(value))
        }
    }
}

fn main() {
    let _checked = domain::Percent::new(50);
    let _forged = domain::Percent(200);
}
```

```text
error[E0603]: tuple struct constructor `Percent` is private
  --> main.rs:13:27
   |
 2 |     pub struct Percent(u8);
   |                        -- a constructor is private if any of the fields is private
...
13 |     let _forged = domain::Percent(200);
   |                           ^^^^^^^ private tuple struct constructor
   |
note: the tuple struct constructor `Percent` is defined here
  --> main.rs:2:5
   |
 2 |     pub struct Percent(u8);
   |     ^^^^^^^^^^^^^^^^^^^^^^^
help: consider making the field publicly accessible
   |
 2 |     pub struct Percent(pub u8);
   |                        +++
```

Единственный путь к значению — конструктор с проверкой, поэтому остальной код может не проверять повторно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
