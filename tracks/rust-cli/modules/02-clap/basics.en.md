---
title: "02 · Parsing arguments with clap: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Parsing arguments with clap: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the first tool](../01-first-tool/overview.en.md), structs and enums of Rust · **Time:** ~1 h

## What this module is about

The manual parsing from the [previous module](../01-first-tool/overview.en.md) grew to forty lines, and there is still no help. Every new option is parsing, a check, a message and a line of documentation, and one day they will diverge. After the module the reader can:

- describe arguments with a struct;
- make flags, default values and lists;
- divide a tool into subcommands.

## The model: a questionnaire

A questionnaire with the fields "name", "age (a number)", "I agree ☐" itself explains what to write and does not let a wrongly filled sheet be accepted. **clap** is the same kind of form: a struct lists the fields, types say what is allowed in them, comments are explanations in small print. The program receives an already filled and checked struct.

```mermaid
flowchart LR
  S["struct Cli"] --> C["clap"]
  A["arguments"] --> C
  C -->|right| V["a Cli value"]
  C -->|wrong| E["a message to stderr, code 2"]
  C -->|"--help"| H["help to stdout, code 0"]
```

The library is added with `cargo add clap --features derive`.

## The first questionnaire

The program from the overview: `product` is a positional argument, `count` is an option with a short and a long name.

```text
$ shop tea
tea x 1 = 250
$ shop tea -c 3
tea x 3 = 750
$ shop tea --count=3
tea x 3 = 750
$ shop --help
Show the price of a product

Usage: shop [OPTIONS] <PRODUCT>

Arguments:
  <PRODUCT>  Product name

Options:
  -c, --count <COUNT>  How many items to buy [default: 1]
  -h, --help           Print help
```

Nobody wrote the help: it is assembled from comments, names and types. The errors are ready too:

```text
$ shop
error: the following required arguments were not provided:
  <PRODUCT>

Usage: shop <PRODUCT>

For more information, try '--help'.
$ echo "code: $?"
code: 2
$ shop tea --count many
error: invalid value 'many' for '--count <COUNT>': invalid digit found in string

For more information, try '--help'.
$ shop tea --cuont 3
error: unexpected argument '--cuont' found

  tip: a similar argument exists: '--count'

Usage: shop --count <COUNT> <PRODUCT>

For more information, try '--help'.
```

- Being required follows from the type: a `String` without a default value is always needed.
- "many" did not turn into a `u32`, and clap named both the option and the reason.
- There is a hint for a typo.
- Code 2 and stderr follow the convention.

## The type decides

```rust
use std::path::PathBuf;

use clap::Parser;

/// Import products from CSV files
#[derive(Parser, Debug)]
#[command(version)]
struct Cli {
    /// Files to read
    #[arg(required = true)]
    files: Vec<PathBuf>,
    /// Where to write the report
    #[arg(short, long, value_name = "FILE")]
    output: Option<PathBuf>,
    /// Only show what would be done
    #[arg(short = 'n', long)]
    dry_run: bool,
    /// More details; repeat for even more
    #[arg(short, long, action = clap::ArgAction::Count)]
    verbose: u8,
}

fn main() {
    println!("{:#?}", Cli::parse());
}
```

```text
$ shop a.csv b.csv -vvn -o report.txt
Cli {
    files: [
        "a.csv",
        "b.csv",
    ],
    output: Some(
        "report.txt",
    ),
    dry_run: true,
    verbose: 2,
}
```

| Field type | Behavior |
|---|---|
| `String`, `u32`, `PathBuf` | a required value |
| `Option<T>` | may be omitted |
| `Vec<T>` | zero or more values |
| `bool` | a flag without a value |
| `u8` with `ArgAction::Count` | how many times it is given |

Any type that can be parsed from a string (`FromStr`) suits. The name `dry_run` turned into `--dry-run`. `-vvn` is three flags joined. `#[command(version)]` added `--version` with the number from `Cargo.toml`.

## Subcommands

When there are several actions, each has its own arguments. An enum describes them:

```rust
use clap::{Parser, Subcommand};

/// Manage the shop catalog
#[derive(Parser)]
struct Cli {
    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand)]
enum Command {
    /// Add a product
    Add {
        name: String,
        #[arg(long)]
        price: u32,
    },
    /// Show products
    List {
        /// Only cheaper than this price
        #[arg(long)]
        cheaper: Option<u32>,
    },
}

fn main() {
    match Cli::parse().command {
        Command::Add { name, price } => println!("added {name} for {price}"),
        Command::List { cheaper: Some(limit) } => println!("products below {limit}"),
        Command::List { cheaper: None } => println!("all products"),
    }
}
```

```text
$ shop add tea --price 250
added tea for 250
$ shop list --cheaper 100
products below 100
$ shop list
all products
$ shop help
Manage the shop catalog

Usage: shop <COMMAND>

Commands:
  add   Add a product
  list  Show products
  help  Print this message or the help of the given subcommand(s)

Options:
  -h, --help  Print help
$ shop add --help
Add a product

Usage: shop add --price <PRICE> <NAME>

Arguments:
  <NAME>  

Options:
      --price <PRICE>  
  -h, --help           Print help
```

The compiler makes sure that `match` has handled all the commands. Each has its own help.

## When to use it

**Suitable:** any tool that other people will run; subcommands; value checks.

**Not suitable, take something else:**

- a single argument in a personal script → [`std::env::args`](../01-first-tool/overview.en.md);
- a tiny binary → `lexopt`: clap adds hundreds of kilobytes and a few seconds of build;
- settings that do not change from run to run → a [configuration file](../05-configuration/overview.en.md).

| | clap | lexopt, pico-args | by hand |
|---|---|---|---|
| Help and hints | ready | written by you | written by you |
| Type checks | by the field type | partly | by hand |
| Size and build | noticeable | small | none |
| Subcommands | yes | by hand | by hand |

## Try it yourself

<details>
<summary>Change `count: u32` to `count: Option<u32>` and remove the default value. What changes in the help and in the code?</summary>


`[default: 1]` disappears, and the code has to decide what to do with `None`. A default value is better set in the questionnaire: the user sees it.


</details>

<details>
<summary>Run `shop --help` and `shop -h` for a struct where the comment of a field consists of two paragraphs. What is the difference?</summary>


`-h` shows the first paragraph, `--help` the whole text.


</details>

<details>
<summary>Add a field `price: u32` with `#[arg(short)]` next to `product` with `#[arg(short)]`. What happens?</summary>


Both want `-p`. The error appears when a debug build is run; it is caught by the test from the [expert file](expert.en.md).


</details>

## Beginner mistakes

- ❌ `count: String` and a manual `parse` → ✅ `u32` at once.
- ❌ `#[arg(long)] force: Option<bool>` → ✅ `bool`: otherwise one has to write `--force true`.
- ❌ An ordinary `//` comment instead of `///` → ✅ only `///` gets into the help.
- ❌ Reading arguments all over the code → ✅ parse once in `main` and pass the values.

## Summary

- A struct describes the command line, clap builds the parser, the help and the errors.
- The type of a field sets whether it is required and how it is checked.
- Subcommands are an enum.

**Next:** an argument pointed to a file, and how to read it without loading it as a whole is in [module 03](../03-files-and-streams/overview.en.md).

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [Rust: macros](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [clap: Derive Tutorial](https://docs.rs/clap/latest/clap/_derive/_tutorial/index.html)
- [clap: Derive Reference](https://docs.rs/clap/latest/clap/_derive/index.html)
