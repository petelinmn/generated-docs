---
title: "05 · Configuration: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## figment: layers as a ready crate

```rust
use figment::{
    Figment,
    providers::{Env, Format, Serialized, Toml},
};
use serde::{Deserialize, Serialize};

#[derive(Debug, Serialize, Deserialize)]
struct Config {
    currency: String,
    report: Report,
}

#[derive(Debug, Serialize, Deserialize)]
struct Report {
    limit: u32,
}

fn main() {
    let defaults = Config { currency: "USD".into(), report: Report { limit: 20 } };
    let figment = Figment::from(Serialized::defaults(defaults))
        .merge(Toml::file("shop.toml"))
        .merge(Env::prefixed("SHOP_").split("__"));

    match figment.extract::<Config>() {
        Ok(config) => {
            println!("{config:?}");
            let source = figment.find_metadata("report.limit").map(|m| m.name.to_string());
            println!("limit from: {}", source.unwrap_or_default());
        }
        Err(error) => eprintln!("shop: {error}"),
    }
}
```

```text
$ printf 'currency = "EUR"\n[report]\nlimit = 50\n' > shop.toml
$ shop
Config { currency: "EUR", report: Report { limit: 50 } }
limit from: TOML file
$ SHOP_REPORT__LIMIT=7 shop
Config { currency: "EUR", report: Report { limit: 7 } }
limit from: `SHOP_` environment variable(s)
$ SHOP_REPORT__LIMIT=many shop
shop: invalid type: found string "many", expected u32 for key "report" > "limit"
  from `SHOP_` environment variable(s) (profile "default", key "REPORT.LIMIT")
```

The layers are described by a list, nesting in variables is set by `__`, and every value remembers its source, both in `find_metadata` and in the text of an error. A similar crate is `config`. For three settings `Option::or` without dependencies is enough.

| | by hand | figment | config |
|---|---|---|---|
| Dependencies | `toml` | more | more |
| The source of a value | written by you | yes | in errors |
| Nested variables | by hand | `split("__")` | `separator("__")` |

## Editing a file and keeping comments

The command `shop config set limit 70` must not erase what a person wrote. `toml::to_string` loses comments, `toml_edit` does not:

```rust
use std::fs;

use anyhow::{Context, Result};
use toml_edit::{DocumentMut, value};

fn main() -> Result<()> {
    let mut document: DocumentMut = fs::read_to_string("shop.toml")?.parse().context("shop.toml")?;
    document["report"]["limit"] = value(70);
    fs::write("shop.toml", document.to_string())?;
    Ok(())
}
```

```text
$ printf '# Prices are in this currency\ncurrency = "EUR"   # not USD!\n\n[report]\nlimit = 50\n' > shop.toml
$ shop; cat shop.toml
# Prices are in this currency
currency = "EUR"   # not USD!

[report]
limit = 70
```

## Secrets

```rust
use secrecy::{ExposeSecret, SecretString};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
struct Config {
    user: String,
    token: SecretString,
}

fn main() -> Result<(), toml::de::Error> {
    let config: Config = toml::from_str("user = 'ann'\ntoken = 'abc-123'")?;
    println!("{config:?}");
    println!("{} {}", config.user, config.token.expose_secret().len());
    Ok(())
}
```

```text
$ shop
Config { user: "ann", token: SecretBox<str>([REDACTED]) }
ann 7
```

`SecretString` (the `secrecy` crate, the `serde` feature) is not printed through `Debug` and erases memory when freed. The order of preference: the store of the OS (the `keyring` crate) → a file with permissions 600 → an environment variable. An argument is unfit for a secret: it is visible in `ps` and in the history of the shell.

## Versions of the format

```rust
use anyhow::{Result, bail};
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[allow(dead_code)]
struct Config {
    limit: u32,
}

fn load(text: &str) -> Result<Config> {
    let mut table: toml::Table = text.parse()?;
    let version = table.get("version").and_then(toml::Value::as_integer).unwrap_or(1);
    match version {
        1 => {
            if let Some(old) = table.remove("rows") {
                eprintln!("warning: `rows` is now called `limit`");
                table.insert("limit".into(), old);
            }
        }
        2 => {}
        other => bail!("configuration version {other} is newer than this program"),
    }
    Ok(table.try_into()?)
}

fn main() {
    for text in ["rows = 5", "version = 2\nlimit = 7", "version = 3"] {
        println!("{:?}", load(text).map_err(|e| e.to_string()));
    }
}
```

```text
$ shop
warning: `rows` is now called `limit`
Ok(Config { limit: 5 })
Ok(Config { limit: 7 })
Err("configuration version 3 is newer than this program")
```

First the file is read as a table, old keys are converted to new ones, then the struct is checked. For a simple renaming `#[serde(alias = "rows")]` is enough.

## A serde reference for settings

| Attribute | Action |
|---|---|
| `default`, `default = "f"` | a missing field |
| `rename_all = "kebab-case"` | the form of keys |
| `alias = "old"` | a second name |
| `deny_unknown_fields` | forbids extras; does not combine with `flatten` |
| `with = "humantime_serde"` | durations like `30s` |
| `try_from = "Raw"` | checking links between fields |
| `skip` | a field only for the program |

## Gotchas

- In TOML everything after `[report]` belongs to the section: a common key appended to the end of the file ends up inside it.
- Environment variables are strings: "false" is not `false` until parsed ([exercise 2](exercises.en.md)).
- `env::set_var` is `unsafe` in edition 2024: changing the environment with several threads is dangerous. Test a function that accepts values, not the environment itself.
- Numbers with a leading zero are forbidden in TOML, dates are a separate type.

## Interview questions

<details>
<summary>What is the order of sources and why?</summary>


The argument, the variable, the project file, the user file, the default: from the closest to the run to the most general.


</details>

<details>
<summary>Why are clap fields made `Option` and the default set separately?</summary>


Otherwise "not given" cannot be told from "the default was given", and the file never works.


</details>

<details>
<summary>There is no file: is it an error?</summary>


If the path was not given, no; if it was set through `--config`, yes.


</details>

<details>
<summary>Where to keep settings on Linux?</summary>


In `$XDG_CONFIG_HOME/<program>`, by default `~/.config/<program>`.


</details>

<details>
<summary>What is dangerous about `deny_unknown_fields`?</summary>


It breaks forward compatibility: an old program does not read the file of a new one.


</details>

<details>
<summary>How to change a file without losing comments?</summary>


`toml_edit`.


</details>

<details>
<summary>Why is a secret not passed as an argument?</summary>


It is visible in the process list and the command history.


</details>

<details>
<summary>How to test code that reads the environment?</summary>


Pass a function or a map instead of `env::var`; or run a process with the needed environment.


</details>

<details>
<summary>How to find out where a value came from?</summary>


Keep the source together with the value, show it with a `config show` command.


</details>

<details>
<summary>How to rename a key?</summary>


`alias` or a conversion of the version with a warning.


</details>

## Code review checklist

- The program works without a file.
- The order of layers is described and covered by a test.
- A typo in a key is visible.
- The error names the file and the line.
- Secrets are not printed and do not get into the project file.
- Relative paths are counted from the file.
- `Config` is assembled in one place.

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [figment](https://docs.rs/figment/latest/figment/)
- [toml_edit](https://docs.rs/toml_edit/latest/toml_edit/)
- [secrecy](https://docs.rs/secrecy/latest/secrecy/)
- [std: env::set_var](https://doc.rust-lang.org/std/env/fn.set_var.html)
