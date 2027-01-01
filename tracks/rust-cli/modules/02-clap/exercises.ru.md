---
title: "Упражнения: 02 · Разбор аргументов с clap"
lang: ru
track: rust-cli
kind: module
doc: exercises
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Разбор аргументов с clap

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Приветствие

**Задача:** программа принимает имя и флаг `-l/--loud`, с которым печатает заглавными.

<details>
<summary>Подсказка</summary>


Структура из двух полей: `String` и `bool`.


</details>

<details>
<summary>Решение</summary>


```rust
use clap::Parser;

/// Greet a client
#[derive(Parser)]
struct Cli {
    /// Client name
    name: String,
    /// Shout
    #[arg(short, long)]
    loud: bool,
}

fn main() {
    let cli = Cli::parse();
    let text = format!("Hello, {}!", cli.name);
    println!("{}", if cli.loud { text.to_uppercase() } else { text });
}
```

```text
$ shop Ann
Hello, Ann!
$ shop --loud Ann
HELLO, ANN!
```


</details>

## 2. Вложенные подкоманды

**Задача:** сделайте `shop order new tea cup` и `shop order cancel 7`.

<details>
<summary>Подсказка</summary>


Вариант перечисления содержит другое перечисление с `#[command(subcommand)]`.


</details>

<details>
<summary>Решение</summary>


```rust
use clap::{Parser, Subcommand};

#[derive(Parser)]
struct Cli {
    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand)]
enum Command {
    /// Work with orders
    #[command(subcommand)]
    Order(Order),
}

#[derive(Subcommand)]
enum Order {
    /// Create an order
    New {
        #[arg(required = true)]
        products: Vec<String>,
    },
    /// Cancel an order
    Cancel { id: u64 },
}

fn main() {
    match Cli::parse().command {
        Command::Order(Order::New { products }) => println!("ordered: {}", products.join(", ")),
        Command::Order(Order::Cancel { id }) => println!("cancelled {id}"),
    }
}
```

```text
$ shop order new tea cup
ordered: tea, cup
$ shop order cancel 7
cancelled 7
```


</details>

## 3. Товар с количеством

**Задача:** аргументы вида `tea:3` разбираются в структуру; без числа — одна штука, ноль запрещён.

<details>
<summary>Подсказка</summary>


Реализуйте `FromStr`; `NonZeroU32` сам отвергнет ноль.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{num::NonZeroU32, str::FromStr};

use clap::Parser;

#[derive(Clone, Debug)]
struct Item {
    name: String,
    count: NonZeroU32,
}

impl FromStr for Item {
    type Err = String;

    fn from_str(text: &str) -> Result<Self, Self::Err> {
        let (name, count) = text.split_once(':').unwrap_or((text, "1"));
        if name.is_empty() {
            return Err("the product name is empty".into());
        }
        let count = count.parse().map_err(|_| format!("wrong quantity {count:?}"))?;
        Ok(Item { name: name.into(), count })
    }
}

#[derive(Parser)]
struct Cli {
    /// NAME or NAME:COUNT
    #[arg(required = true)]
    items: Vec<Item>,
}

fn main() {
    for item in Cli::parse().items {
        println!("{} x{}", item.name, item.count);
    }
}
```

```text
$ shop tea:3 cup
tea x3
cup x1
$ shop tea:0
error: invalid value 'tea:0' for '<ITEMS>...': wrong quantity "0"

For more information, try '--help'.
```


</details>

## 4. Подробность вывода

**Задача:** сделайте многоразовый набор `-v`, `-vv`, `-q`, который превращается в уровень журнала; `-q` и `-v` вместе запрещены.

<details>
<summary>Подсказка</summary>


`ArgAction::Count`, `global = true`, `conflicts_with`.


</details>

<details>
<summary>Решение</summary>


```rust
use clap::{Args, Parser, ValueEnum};

#[derive(Clone, Copy, Debug, PartialEq, ValueEnum)]
enum Level {
    Error,
    Warn,
    Info,
    Debug,
}

#[derive(Args)]
struct Verbosity {
    #[arg(short, long, action = clap::ArgAction::Count, global = true)]
    verbose: u8,
    #[arg(short, long, global = true, conflicts_with = "verbose")]
    quiet: bool,
}

impl Verbosity {
    fn level(&self) -> Level {
        match (self.quiet, self.verbose) {
            (true, _) => Level::Error,
            (_, 0) => Level::Warn,
            (_, 1) => Level::Info,
            _ => Level::Debug,
        }
    }
}

#[derive(Parser)]
struct Cli {
    #[command(flatten)]
    verbosity: Verbosity,
}

fn main() {
    println!("{:?}", Cli::parse().verbosity.level());
}
```

```text
$ shop
Warn
$ shop -vv
Debug
$ shop -q
Error
$ shop -qv
error: the argument '--quiet' cannot be used with '--verbose...'

Usage: shop --quiet

For more information, try '--help'.
```


</details>
