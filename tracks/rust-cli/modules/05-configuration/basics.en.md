---
title: "05 · Configuration: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arguments with clap](../02-clap/overview.en.md), [errors](../04-errors/overview.en.md) · **Time:** ~50 min

## What this module is about

The catalog of the shop is always in one place, the currency is always euro, but every command requires `--catalog … --currency EUR`. After the module the reader can:

- read a settings file into a struct;
- set default values;
- stack a file, the environment and arguments in the right order.

## The model: a pile of transparent sheets

Factory values are printed on the bottom sheet. A transparent sheet of the user is put on top: where something is written, it is visible, where it is empty, the lower one shows through. The next sheet is environment variables, the topmost is the arguments of the command. The program looks at the pile from above and sees one value for every setting.

```mermaid
flowchart TD
  A["argument --limit 5"] --> E["variable SHOP_LIMIT"] --> F["file shop.toml"] --> D["default 20"]
  A -.->|"more important"| R["result: 5"]
```

The order has a simple explanation: the argument was typed just now, the file was written long ago.

## A file into a struct

**TOML** is a format for settings: "key = value" pairs, sections in brackets, `#` comments. The `toml` crate understands it, and `serde` turns it into a struct ([I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)):

```toml
catalog = "data/catalog.json"
currency = "EUR"

[report]
limit = 50
```

```rust
use std::path::PathBuf;

use anyhow::{Context, Result};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[serde(default)]
struct Config {
    catalog: PathBuf,
    currency: String,
    report: Report,
}

#[derive(Debug, Deserialize)]
#[serde(default)]
struct Report {
    limit: u32,
    color: bool,
}

impl Default for Config {
    fn default() -> Self {
        Self { catalog: "catalog.json".into(), currency: "USD".into(), report: Report::default() }
    }
}

impl Default for Report {
    fn default() -> Self {
        Self { limit: 20, color: true }
    }
}

fn load(path: &str) -> Result<Config> {
    let text = std::fs::read_to_string(path).with_context(|| format!("cannot read {path}"))?;
    toml::from_str(&text).with_context(|| format!("wrong configuration {path}"))
}

fn main() -> Result<()> {
    println!("{:#?}", load("shop.toml")?);
    Ok(())
}
```

```text
$ shop
Config {
    catalog: "data/catalog.json",
    currency: "EUR",
    report: Report {
        limit: 50,
        color: true,
    },
}
$ echo 'currency = 5' > shop.toml
$ shop
Error: wrong configuration shop.toml

Caused by:
    TOML parse error at line 1, column 12
      |
    1 | currency = 5
      |            ^
    invalid type: integer `5`, expected a string
```

- `#[serde(default)]` on a struct takes what is missing from `Default`: there is no `color` in the file, but it is in the result.
- A nested struct is the section `[report]`.
- The error names the line, the column and the expected type; the context adds the name of the file.

## Layers

The program from the overview assembles one value from four places. The fields here are `Option`: "not given" has to differ from "given 20". That is why the clap option has **no** `default_value`: with it the top sheet would always be filled.

- A missing file is not an error but an empty sheet.
- A file that exists but is broken is an error: silently taking the defaults would hide a typo.
- A wrong variable is an error too.

For the pair "an argument and a variable" `env` in clap is enough ([module 02](../02-clap/overview.en.md)).

## When to use it

A file is **suitable** for more than three stable settings, settings of a project in a repository, nested data.

**Not suitable, take something else:**

- the value changes from run to run → an argument;
- a secret → an environment variable or the store of the OS, but not a file in the repository;
- the data of the program (a catalog, a history) → a separate data file: the user does not edit it by hand.

| Format | Comments | Suitable for |
|---|---|---|
| TOML | yes | settings, familiar in Rust |
| YAML | yes | deep nesting; indentation and implicit types let you down |
| JSON | no | data for programs |
| INI | yes | the simplest pairs, there is no standard |

## Try it yourself

<details>
<summary>Add `default_value_t = 20` to the `--limit` option. Why did the file stop working?</summary>


clap always gives a number, and the lower layers never get their turn.


</details>

<details>
<summary>Write `limt = 50` in the file. What happens?</summary>


Nothing: the unknown key is skipped. How to make it an error is in [advanced](advanced.en.md).


</details>

<details>
<summary>Run `SHOP_LIMIT= shop`. What happens?</summary>


The variable exists but is empty: `"" is not a number`. Often an empty one is treated as missing: decide and describe it.


</details>

## Beginner mistakes

- ❌ Requiring a file to start → ✅ defaults for everything.
- ❌ Looking for `shop.toml` next to the executable → ✅ the current folder and the settings folder of the OS.
- ❌ Silently ignoring a broken file → ✅ an error with the place.
- ❌ Reading environment variables all over the code → ✅ assemble `Config` once in `main`.

## Summary

- Settings are layers; the top one is the argument.
- `serde` and `Default` give a struct from an incomplete file.
- A missing file is normal, a broken one is an error.

**Next:** a report is read both by people and by scripts. How to please both is in [module 06](../06-output/overview.en.md).

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [toml](https://docs.rs/toml/latest/toml/)
- [serde: field default](https://serde.rs/attr-default.html)
- [clig.dev: Configuration](https://clig.dev/#configuration)
