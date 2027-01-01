---
title: "04 · Ошибки для пользователя: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Ошибки для пользователя: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Виды ошибок: thiserror

Скрипту важно отличить «товара нет» от «каталог не читается». Для этого ошибка должна быть перечислением:

```rust
use std::{io, path::PathBuf, process::ExitCode};

use thiserror::Error;

#[derive(Debug, Error)]
enum CatalogError {
    #[error("no product {0:?}")]
    NotFound(String),
    #[error("cannot read {path}")]
    Read { path: PathBuf, source: io::Error },
    #[error("line {line}: wrong price {text:?}")]
    Price { line: usize, text: String },
}

impl CatalogError {
    fn exit_code(&self) -> u8 {
        match self {
            Self::NotFound(_) => 1,
            Self::Read { .. } => 74,
            Self::Price { .. } => 65,
        }
    }
}

fn find(path: &str, wanted: &str) -> Result<u32, CatalogError> {
    let text = std::fs::read_to_string(path)
        .map_err(|source| CatalogError::Read { path: path.into(), source })?;
    for (index, line) in text.lines().enumerate() {
        let (name, price) = line.split_once(',').unwrap_or((line, ""));
        if name == wanted {
            return price
                .parse()
                .map_err(|_| CatalogError::Price { line: index + 1, text: price.into() });
        }
    }
    Err(CatalogError::NotFound(wanted.into()))
}

fn main() -> ExitCode {
    let args: Vec<String> = std::env::args().collect();
    match find(&args[1], &args[2]) {
        Ok(price) => {
            println!("{price}");
            ExitCode::SUCCESS
        }
        Err(error) => {
            eprintln!("shop: {error}");
            ExitCode::from(error.exit_code())
        }
    }
}
```

```text
$ printf 'tea,250\ncup,x\n' > c.csv
$ shop c.csv tea
250
$ shop c.csv lamp; echo "code: $?"
shop: no product "lamp"
code: 1
$ shop c.csv cup; echo "code: $?"
shop: line 2: wrong price "x"
code: 65
$ shop none.csv tea; echo "code: $?"
shop: cannot read none.csv
code: 74
```

`thiserror` пишет за вас `Display` и `source`. Поле с именем `source` становится причиной. Здесь напечатан только верхний слой: цепочку даёт `{:#}` у `anyhow::Error::from(error)` или обход `source()` ([упражнение 3](exercises.ru.md)). Коды 64–78 — соглашение `sysexits.h` из BSD; его не обязаны знать, поэтому опишите коды в справке.

## Вид ошибки внутри anyhow

```rust
use std::{io, process::ExitCode};

use anyhow::{Context, Result};

fn run() -> Result<()> {
    let path = std::env::args().nth(1).context("specify a file")?;
    let text = std::fs::read_to_string(&path).with_context(|| format!("cannot read {path}"))?;
    println!("{}", text.len());
    Ok(())
}

fn code(error: &anyhow::Error) -> u8 {
    let io = error.chain().find_map(|cause| cause.downcast_ref::<io::Error>());
    match io.map(io::Error::kind) {
        Some(io::ErrorKind::NotFound) => 66,
        Some(io::ErrorKind::PermissionDenied) => 77,
        Some(_) => 74,
        None => 1,
    }
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::from(code(&error))
        }
    }
}
```

```text
$ shop none.txt; echo "code: $?"
shop: cannot read none.txt: No such file or directory (os error 2)
code: 66
$ shop /etc/shadow; echo "code: $?"
shop: cannot read /etc/shadow: Permission denied (os error 13)
code: 77
$ shop; echo "code: $?"
shop: specify a file
code: 1
```

Контекст не стирает исходную ошибку: `chain()` перебирает слои, `downcast_ref` проверяет тип.

## Не останавливаться на первой

При проверке файла из тысячи строк исправлять по одной ошибке за запуск мучительно:

```rust
use std::process::ExitCode;

fn check(line: &str) -> Result<u32, String> {
    let (_, price) = line.split_once(',').ok_or("no comma")?;
    price.trim().parse().map_err(|_| format!("wrong price {price:?}"))
}

fn main() -> ExitCode {
    let text = "tea,250\ncup\nlamp,x\npot,400";
    let mut total = 0;
    let mut problems = 0;
    for (number, line) in text.lines().enumerate() {
        match check(line) {
            Ok(price) => total += price,
            Err(problem) => {
                problems += 1;
                eprintln!("orders.csv:{}: {problem}", number + 1);
            }
        }
    }
    println!("total {total}");
    if problems > 0 {
        eprintln!("shop: {problems} lines skipped");
        return ExitCode::FAILURE;
    }
    ExitCode::SUCCESS
}
```

```text
$ shop
orders.csv:2: no comma
orders.csv:3: wrong price "x"
total 650
shop: 2 lines skipped
$ echo "code: $?"
code: 1
```

Вид `файл:строка: сообщение` понимают редакторы: по нему можно щёлкнуть. Решите и опишите, что означает частичный успех: здесь итог напечатан, но код 1.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `map_err(|_| "ошибка")` | причина потеряна | `context` |
| решение по тексту: `e.to_string().contains("found")` | текст изменится | `kind()`, вариант |
| ошибка печатается на каждом уровне | одно и то же трижды | печатать один раз, в `main` |
| `#[from]` для `io::Error` | не видно, какой файл | вариант с путём |
| секреты в сообщении | попадут в журнал | не включать пароль и токен |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)

## Источники

- [thiserror](https://docs.rs/thiserror/latest/thiserror/)
- [anyhow: Error](https://docs.rs/anyhow/latest/anyhow/struct.Error.html)
- [sysexits(3)](https://man.freebsd.org/cgi/man.cgi?query=sysexits)
