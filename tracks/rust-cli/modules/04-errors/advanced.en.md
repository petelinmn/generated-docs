---
title: "04 · Errors for the user: advanced"
lang: en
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

# 04 · Errors for the user: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Kinds of errors: thiserror

It matters to a script to tell "there is no product" from "the catalog cannot be read". For that the error has to be an enum:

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

`thiserror` writes `Display` and `source` for you. A field named `source` becomes the cause. Only the top layer is printed here: the chain is given by `{:#}` of `anyhow::Error::from(error)` or by walking `source()` ([exercise 3](exercises.en.md)). Codes 64–78 are the `sysexits.h` convention from BSD; nobody has to know it, so describe the codes in the help.

## The kind of an error inside anyhow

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

Context does not erase the original error: `chain()` goes over the layers, `downcast_ref` checks the type.

## Not stopping at the first one

When a file of a thousand lines is checked, fixing one error per run is painful:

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

Editors understand the form `file:line: message`: it can be clicked. Decide and describe what a partial success means: here the total is printed, but the code is 1.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `map_err(|_| "error")` | the cause is lost | `context` |
| a decision by the text: `e.to_string().contains("found")` | the text will change | `kind()`, a variant |
| the error is printed at every level | the same thing three times | print once, in `main` |
| `#[from]` for `io::Error` | it is not visible which file | a variant with a path |
| secrets in a message | they get into a log | do not include a password or a token |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)

## Sources

- [thiserror](https://docs.rs/thiserror/latest/thiserror/)
- [anyhow: Error](https://docs.rs/anyhow/latest/anyhow/struct.Error.html)
- [sysexits(3)](https://man.freebsd.org/cgi/man.cgi?query=sysexits)
