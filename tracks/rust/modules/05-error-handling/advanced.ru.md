---
title: "05 · Обработка ошибок: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-08
---

# 05 · Обработка ошибок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Свой тип ошибки

```rust
use std::error::Error;
use std::fmt;
use std::num::ParseIntError;

#[derive(Debug)]
enum ConfigError {
    Missing(&'static str),
    BadPort(ParseIntError),
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        match self {
            ConfigError::Missing(key) => write!(f, "missing key {key}"),
            ConfigError::BadPort(_) => write!(f, "invalid port"),
        }
    }
}

impl Error for ConfigError {
    fn source(&self) -> Option<&(dyn Error + 'static)> {
        match self {
            ConfigError::BadPort(e) => Some(e),
            ConfigError::Missing(_) => None,
        }
    }
}

// This lets `?` convert the library error into ours.
impl From<ParseIntError> for ConfigError {
    fn from(e: ParseIntError) -> Self {
        ConfigError::BadPort(e)
    }
}

fn port(value: Option<&str>) -> Result<u16, ConfigError> {
    let text = value.ok_or(ConfigError::Missing("port"))?;
    Ok(text.parse()?)
}

fn main() {
    for input in [Some("80"), None, Some("99999")] {
        match port(input) {
            Ok(p) => println!("port {p}"),
            Err(e) => {
                print!("{e}");
                let mut cause = e.source();
                while let Some(c) = cause {
                    print!(": {c}");
                    cause = c.source();
                }
                println!();
            }
        }
    }
}
```

```text
port 80
missing key port
invalid port: number too large to fit in target type
```

`Display` описывает только этот уровень; причину отдаёт `source`. Тогда цепочка не дублируется.

## Box dyn Error

```rust
use std::error::Error;
use std::num::ParseIntError;

fn run(text: &str) -> Result<(), Box<dyn Error + Send + Sync>> {
    let n: u32 = text.parse()?; // any error type converts into the box
    if n == 0 {
        return Err("zero is not allowed".into());
    }
    println!("{n}");
    Ok(())
}

fn main() {
    for input in ["5", "0", "x"] {
        if let Err(e) = run(input) {
            println!(
                "{e}, parse error: {}",
                e.downcast_ref::<ParseIntError>().is_some()
            );
        }
    }
}
```

```text
5
zero is not allowed, parse error: false
invalid digit found in string, parse error: true
```

## thiserror

`src/main.rs`:

```rust
use std::num::ParseIntError;

#[derive(Debug, thiserror::Error)]
enum ConfigError {
    #[error("missing key {0}")]
    Missing(&'static str),
    #[error("invalid port")]
    BadPort(#[from] ParseIntError), // generates From and source()
}

fn port(value: Option<&str>) -> Result<u16, ConfigError> {
    Ok(value.ok_or(ConfigError::Missing("port"))?.parse()?)
}

fn main() {
    println!("{}", port(None).unwrap_err());
    let e = port(Some("x")).unwrap_err();
    println!("{e} / {}", std::error::Error::source(&e).unwrap());
}
```

```console
$ cargo run -q
missing key port
invalid port / invalid digit found in string
```

Макрос пишет за вас то, что было выше вручную. Тип остаётся обычным `enum`, и вызывающий может разобрать варианты.

## anyhow

`src/main.rs`:

```rust
use anyhow::{Context, Result, bail, ensure};
use std::io::{Error, ErrorKind};

// Stands in for a file read: real OS messages depend on the system language.
fn read(path: &str) -> std::io::Result<String> {
    match path {
        "port.txt" => Ok("80".to_string()),
        _ => Err(Error::new(ErrorKind::NotFound, "no such file")),
    }
}

fn read_port(path: &str) -> Result<u16> {
    let text = read(path).with_context(|| format!("reading {path}"))?;
    let port: u16 = text.trim().parse().context("parsing the port")?;
    ensure!(port >= 1024, "port {port} is reserved");
    if port == 9999 {
        bail!("port {port} is taken");
    }
    Ok(port)
}

fn main() {
    let missing = read_port("missing.txt").unwrap_err();
    println!("{missing}");
    println!("{missing:#}");
    println!("{}", read_port("port.txt").unwrap_err());
    println!("{}", missing.downcast_ref::<std::io::Error>().is_some());
}
```

```console
$ cargo run -q
reading missing.txt
reading missing.txt: no such file
port 80 is reserved
true
```

`{}` показывает верхний контекст, `{:#}` — всю цепочку. В публичном API библиотеки `anyhow::Error` лишает вызывающего возможности разбирать ошибки по вариантам.

## Много результатов сразу

```rust
fn main() {
    let good: Result<Vec<i32>, _> = ["1", "2"].iter().map(|s| s.parse::<i32>()).collect();
    let bad: Result<Vec<i32>, _> = ["1", "x", "y"].iter().map(|s| s.parse::<i32>()).collect();
    println!("{good:?}");
    println!("{bad:?}"); // stops at the first error

    let (ok, failed): (Vec<_>, Vec<_>) = ["1", "x", "3"]
        .iter()
        .map(|s| s.parse::<i32>())
        .partition(Result::is_ok);
    println!("{} {}", ok.len(), failed.len());

    let r: Result<i32, String> = Err("boom".into());
    println!("{:?}", r.as_ref().map_err(|e| e.len()));
    println!("{} {:?}", r.clone().unwrap_or(0), r.ok());

    let maybe: Option<Result<i32, String>> = Some(Ok(1));
    println!("{:?}", maybe.transpose());
}
```

```text
Ok([1, 2])
Err(ParseIntError { kind: InvalidDigit })
2 1
Err(4)
0 None
Ok(Some(1))
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [The Book: error handling](https://doc.rust-lang.org/book/ch09-00-error-handling.html)
- [std::result](https://doc.rust-lang.org/std/result/)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html)
- [std::panic](https://doc.rust-lang.org/std/panic/)
- [thiserror](https://docs.rs/thiserror/2.0.21/thiserror/)
- [anyhow](https://docs.rs/anyhow/1.0.105/anyhow/)
