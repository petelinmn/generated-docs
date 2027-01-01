---
title: "05 · Configuration"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 05-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Configuration

🌐 [Русский](overview.ru.md) · **English**

> Settings are stacked in layers: defaults, a file, the environment, arguments. The closer to the command, the more important.

## In brief

The module is about what nobody wants to write in every command: a configuration file, environment variables, priorities and the place of the file in different OSes.

## Key ideas

- A TOML file is read into a struct through `serde`.
- The program works without a file: everything has a default value.
- The order: the argument → the variable → the file → the default.
- The OS chooses the place of the file: the `directories` crate.
- A typo in a key has to be an error, not silence.

## Minimal example

```rust
use std::{env, fs, io::ErrorKind};

use anyhow::{Context, Result};
use clap::Parser;
use serde::Deserialize;

#[derive(Parser)]
struct Cli {
    /// Rows in the report
    #[arg(long)]
    limit: Option<u32>,
}

#[derive(Deserialize, Default)]
struct FileConfig {
    limit: Option<u32>,
}

fn from_file(path: &str) -> Result<FileConfig> {
    match fs::read_to_string(path) {
        Ok(text) => toml::from_str(&text).with_context(|| format!("wrong configuration {path}")),
        Err(error) if error.kind() == ErrorKind::NotFound => Ok(FileConfig::default()),
        Err(error) => Err(error).with_context(|| format!("cannot read {path}")),
    }
}

fn from_env(name: &str) -> Result<Option<u32>> {
    let Ok(text) = env::var(name) else { return Ok(None) };
    text.parse().map(Some).with_context(|| format!("{name}={text:?} is not a number"))
}

fn main() -> Result<()> {
    let cli = Cli::parse();
    let limit = cli
        .limit
        .or(from_env("SHOP_LIMIT")?)
        .or(from_file("shop.toml")?.limit)
        .unwrap_or(20);
    println!("limit {limit}");
    Ok(())
}
```

```text
$ shop
limit 20
$ echo 'limit = 50' > shop.toml; shop
limit 50
$ SHOP_LIMIT=70 shop
limit 70
$ SHOP_LIMIT=70 shop --limit 5
limit 5
```

## When to use it and when not

| Task | Choice |
|---|---|
| changes every time | an argument |
| own for a user or a project | a file |
| CI, a container, a secret | an environment variable |
| nobody changes it | a constant |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a TOML file, default values, the order of layers |
| [2. Advanced](advanced.en.md) | OS folders, strict checks, merging, the config command |
| [3. Expert](expert.en.md) | figment, editing a file with comments, secrets, versions, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 05-configuration level 5` |
| 6. Tests | not created yet — `/learn rust-cli 05-configuration level 6` |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
