---
title: "02 · Parsing arguments with clap"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 02-clap
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Parsing arguments with clap

🌐 [Русский](overview.ru.md) · **English**

> clap turns a Rust struct into a command line parser: fields become arguments, comments become help, types become checks.

## In brief

The module is about the `clap` crate: how to describe arguments, flags and subcommands and get ready help, version and error messages.

## Key ideas

- `#[derive(Parser)]` on a struct and a call of `Cli::parse()` are enough.
- A field without an attribute is a positional argument, with `#[arg(short, long)]` it is an option.
- The type of the field decides: `bool` is a flag, `Option<T>` is optional, `Vec<T>` is several.
- A `///` comment gets into the help.
- Subcommands are an enum with `#[derive(Subcommand)]`.

## Minimal example

```rust
use clap::Parser;

/// Show the price of a product
#[derive(Parser)]
struct Cli {
    /// Product name
    product: String,
    /// How many items to buy
    #[arg(short, long, default_value_t = 1)]
    count: u32,
}

fn main() {
    let cli = Cli::parse();
    println!("{} x {} = {}", cli.product, cli.count, cli.count * 250);
}
```

```text
$ shop tea --count 3
tea x 3 = 750
```

## When to use it and when not

| Task | Choice |
|---|---|
| a tool with options and subcommands | clap |
| one argument | `std::env::args` |
| file size and build time matter | `lexopt`, `pico-args` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | derive, flags and values, subcommands, help |
| [2. Advanced](advanced.en.md) | value checks, enumerations, groups, shared options, the environment |
| [3. Expert](expert.en.md) | the builder, parsing in tests, reference, compatibility, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 02-clap level 5` |
| 6. Tests | not created yet — `/learn rust-cli 02-clap level 6` |

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [Rust: macros](../../../rust/modules/17-macros/overview.en.md)
