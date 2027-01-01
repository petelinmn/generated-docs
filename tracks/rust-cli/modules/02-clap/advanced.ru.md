---
title: "02 · Разбор аргументов с clap: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Разбор аргументов с clap: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Проверка значений

```rust
use clap::{Parser, ValueEnum};

#[derive(Clone, Copy, Debug, ValueEnum)]
enum Format {
    Table,
    Json,
    /// Comma-separated values
    Csv,
}

fn discount(text: &str) -> Result<u8, String> {
    let value: u8 = text.trim_end_matches('%').parse().map_err(|_| "expected a number".to_string())?;
    if value > 90 {
        return Err("a discount above 90% is not allowed".to_string());
    }
    Ok(value)
}

#[derive(Parser, Debug)]
struct Cli {
    #[arg(long, value_enum, default_value_t = Format::Table)]
    format: Format,
    #[arg(long, value_parser = discount, default_value = "0%")]
    discount: u8,
    #[arg(long, value_parser = clap::value_parser!(u32).range(1..=100), default_value_t = 20)]
    limit: u32,
}

fn main() {
    println!("{:?}", Cli::parse());
}
```

```text
$ shop --format json --discount 15% --limit 5
Cli { format: Json, discount: 15, limit: 5 }
$ shop --format xml
error: invalid value 'xml' for '--format <FORMAT>'
  [possible values: table, json, csv]

For more information, try '--help'.
$ shop --discount 95
error: invalid value '95' for '--discount <DISCOUNT>': a discount above 90% is not allowed

For more information, try '--help'.
$ shop --limit 0
error: invalid value '0' for '--limit <LIMIT>': 0 is not in 1..=100

For more information, try '--help'.
```

- `ValueEnum` перечисляет допустимые слова: они видны в справке и в ошибке.
- `value_parser = функция` — своя проверка; текст ошибки попадает к пользователю.
- `value_parser!(u32).range(1..=100)` — диапазон.

Проверка на границе избавляет остальной код от сомнений: `Format` внутри программы уже не строка.

## Связи между опциями

```rust
use clap::{Args, Parser};

#[derive(Args, Debug)]
#[group(required = true, multiple = false)]
struct Source {
    /// Product id
    #[arg(long)]
    id: Option<u64>,
    /// Product name
    #[arg(long)]
    name: Option<String>,
}

#[derive(Parser, Debug)]
struct Cli {
    #[command(flatten)]
    source: Source,
    /// Delete without a question
    #[arg(long)]
    yes: bool,
    /// Explain what would be deleted
    #[arg(long, conflicts_with = "yes")]
    dry_run: bool,
    #[arg(long, requires = "login")]
    password_file: Option<String>,
    #[arg(long)]
    login: Option<String>,
}

fn main() {
    println!("{:?}", Cli::parse().source);
}
```

```text
$ shop --id 5
Source { id: Some(5), name: None }
$ shop
error: the following required arguments were not provided:
  <--id <ID>|--name <NAME>>

Usage: shop <--id <ID>|--name <NAME>>

For more information, try '--help'.
$ shop --id 5 --name tea
error: the argument '--id <ID>' cannot be used with '--name <NAME>'

Usage: shop <--id <ID>|--name <NAME>>

For more information, try '--help'.
$ shop --id 5 --yes --dry-run
error: the argument '--yes' cannot be used with '--dry-run'

Usage: shop --yes <--id <ID>|--name <NAME>>

For more information, try '--help'.
$ shop --id 5 --password-file p.txt
error: the following required arguments were not provided:
  --login <LOGIN>

Usage: shop --login <LOGIN> --password-file <PASSWORD_FILE> <--id <ID>|--name <NAME>>

For more information, try '--help'.
```

| Атрибут | Смысл |
|---|---|
| `#[group(required = true, multiple = false)]` | ровно одна из группы |
| `conflicts_with = "x"` | нельзя вместе |
| `requires = "x"` | нельзя без |
| `required_unless_present = "x"` | нужна, если нет другой |

## Общие опции и окружение

```rust
use std::path::PathBuf;

use clap::{Args, Parser, Subcommand};

#[derive(Args, Debug)]
struct Shared {
    /// Catalog file
    #[arg(long, env = "SHOP_CATALOG", default_value = "catalog.json", global = true)]
    catalog: PathBuf,
}

#[derive(Parser, Debug)]
#[command(name = "shop", version, propagate_version = true)]
struct Cli {
    #[command(flatten)]
    shared: Shared,
    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand, Debug)]
enum Command {
    List,
    #[command(alias = "rm")]
    Remove { id: u64 },
}

fn main() {
    let cli = Cli::parse();
    println!("{} {:?}", cli.shared.catalog.display(), cli.command);
}
```

```text
$ shop list
catalog.json List
$ SHOP_CATALOG=/srv/shop.json shop list
/srv/shop.json List
$ SHOP_CATALOG=/srv/shop.json shop rm 5 --catalog my.json
my.json Remove { id: 5 }
$ shop list --help
Usage: shop list [OPTIONS]

Options:
      --catalog <CATALOG>  Catalog file [env: SHOP_CATALOG=] [default: catalog.json]
  -h, --help               Print help
  -V, --version            Print version
```

`#[command(flatten)]` вставляет поля другой структуры: общие опции описаны один раз. `global = true` разрешает писать их и после подкоманды. `env` (возможность `env` крейта) задаёт приоритет: аргумент → переменная → значение по умолчанию. Для секретов добавьте `hide_env_values = true`, иначе текущее значение окажется в справке. `alias` принимает старое имя команды и не показывает его.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| проверка допустимых слов через `match` по строке | нет в справке | `ValueEnum` |
| проверка существования файла в `value_parser` | между проверкой и чтением файл исчезнет | проверять при открытии |
| обязательная опция | длинная команда | позиционный аргумент |
| `unwrap` на `Option` после разбора | паника | `required`, значение по умолчанию или группа |

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [Rust: макросы](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [clap: ValueEnum](https://docs.rs/clap/latest/clap/trait.ValueEnum.html)
- [clap: Validation](https://docs.rs/clap/latest/clap/_derive/_tutorial/index.html)
- [clap: ArgGroup](https://docs.rs/clap/latest/clap/struct.ArgGroup.html)
