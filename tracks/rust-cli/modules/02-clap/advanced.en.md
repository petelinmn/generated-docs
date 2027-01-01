---
title: "02 · Parsing arguments with clap: advanced"
lang: en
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

# 02 · Parsing arguments with clap: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Value checks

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

- `ValueEnum` lists the allowed words: they are visible in the help and in the error.
- `value_parser = function` is your own check; the text of the error gets to the user.
- `value_parser!(u32).range(1..=100)` is a range.

A check at the border saves the rest of the code from doubts: `Format` inside the program is no longer a string.

## Links between options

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

| Attribute | Meaning |
|---|---|
| `#[group(required = true, multiple = false)]` | exactly one of the group |
| `conflicts_with = "x"` | not together |
| `requires = "x"` | not without |
| `required_unless_present = "x"` | needed if the other is absent |

## Shared options and the environment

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

`#[command(flatten)]` inserts the fields of another struct: shared options are described once. `global = true` allows them after the subcommand too. `env` (the `env` feature of the crate) sets the priority: the argument → the variable → the default value. For secrets add `hide_env_values = true`, otherwise the current value ends up in the help. `alias` accepts an old name of a command and does not show it.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| checking allowed words with `match` on a string | absent from the help | `ValueEnum` |
| checking that a file exists in `value_parser` | the file disappears between the check and the reading | check on opening |
| a required option | a long command | a positional argument |
| `unwrap` on an `Option` after parsing | a panic | `required`, a default value or a group |

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [Rust: macros](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [clap: ValueEnum](https://docs.rs/clap/latest/clap/trait.ValueEnum.html)
- [clap: Validation](https://docs.rs/clap/latest/clap/_derive/_tutorial/index.html)
- [clap: ArgGroup](https://docs.rs/clap/latest/clap/struct.ArgGroup.html)
