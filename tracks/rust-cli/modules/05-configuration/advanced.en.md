---
title: "05 · Configuration: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# 05 · Configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Where the file lies

```rust
use directories::ProjectDirs;

fn main() {
    let dirs = ProjectDirs::from("com", "Example", "shop").expect("no home folder");
    println!("config: {}", dirs.config_dir().display());
    println!("data:   {}", dirs.data_dir().display());
    println!("cache:  {}", dirs.cache_dir().display());
    println!("state:  {:?}", dirs.state_dir());
}
```

```text
$ shop
config: /home/ann/.config/shop
data:   /home/ann/.local/share/shop
cache:  /home/ann/.cache/shop
state:  Some("/home/ann/.local/state/shop")
$ XDG_CONFIG_HOME=/tmp/conf shop | head -n 1
config: /tmp/conf/shop
```

| | Linux | macOS | Windows |
|---|---|---|---|
| settings | `$XDG_CONFIG_HOME` or `~/.config` | `~/Library/Application Support` | `%APPDATA%` (Roaming) |
| data | `~/.local/share` | `~/Library/Application Support` | `%APPDATA%` |
| cache | `~/.cache` | `~/Library/Caches` | `%LOCALAPPDATA%` |

A cache can be deleted without losses, so do not put data there. Many tools on macOS still use `~/.config`; the main thing is to write the path in the help and give a `--config` option.

Settings of a project are looked for upwards from the current folder, as git and cargo do:

```rust
use std::{env, path::PathBuf};

fn find() -> Option<PathBuf> {
    let current = env::current_dir().ok()?;
    current.ancestors().map(|folder| folder.join("shop.toml")).find(|path| path.is_file())
}

fn main() {
    match find() {
        Some(path) => println!("{}", path.display()),
        None => println!("no shop.toml here or above"),
    }
}
```

```text
$ mkdir -p a/b/c; touch a/shop.toml
$ shop
no shop.toml here or above
$ cd a/b/c; shop
/home/ann/shop/a/shop.toml
```

Such a file could have come with somebody else's repository. Do not let it run commands without an explicit consent of the user.

## Strict checks

```rust
use serde::Deserialize;

#[derive(Debug, Deserialize)]
#[serde(deny_unknown_fields, rename_all = "kebab-case")]
#[allow(dead_code)]
struct Config {
    #[serde(default = "twenty")]
    row_limit: u32,
    #[serde(default)]
    mode: Mode,
}

#[derive(Debug, Default, Deserialize)]
#[serde(rename_all = "lowercase")]
enum Mode {
    #[default]
    Table,
    Json,
}

fn twenty() -> u32 {
    20
}

fn main() {
    for text in ["row-limit = 5", "mode = \"json\"", "row-limt = 5", "mode = \"xml\""] {
        match toml::from_str::<Config>(text) {
            Ok(config) => println!("{config:?}"),
            Err(error) => print!("{error}"),
        }
    }
}
```

```text
$ shop
Config { row_limit: 5, mode: Table }
Config { row_limit: 20, mode: Json }
TOML parse error at line 1, column 1
  |
1 | row-limt = 5
  | ^^^^^^^^
unknown field `row-limt`, expected `row-limit` or `mode`
TOML parse error at line 1, column 8
  |
1 | mode = "xml"
  |        ^^^^^
unknown variant `xml`, expected `table` or `json`
```

`deny_unknown_fields` catches typos and suggests names. The other side: an old version of the program will refuse a file with new keys. A compromise is a warning about unknown keys (the `serde_ignored` crate).

## Merging files

```rust
use serde::Deserialize;

#[derive(Debug, Default, Deserialize)]
struct Partial {
    currency: Option<String>,
    limit: Option<u32>,
    tags: Option<Vec<String>>,
}

impl Partial {
    /// Values of `self` win over values of `lower`.
    fn or(self, lower: Self) -> Self {
        Self {
            currency: self.currency.or(lower.currency),
            limit: self.limit.or(lower.limit),
            tags: self.tags.or(lower.tags),
        }
    }
}

fn main() -> Result<(), toml::de::Error> {
    let user: Partial = toml::from_str("currency = 'EUR'\ntags = ['new']")?;
    let project: Partial = toml::from_str("limit = 5\ntags = ['sale']")?;
    println!("{:?}", project.or(user));
    Ok(())
}
```

```text
$ shop
Partial { currency: Some("EUR"), limit: Some(5), tags: Some(["sale"]) }
```

Lists are replaced as a whole here, not added. This has to be decided and described: "replace" is predictable, "add" needs a way to remove a value.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `#[serde(default)]` on a `u32` without a function | the default is 0 | `default = "twenty"` or `Default` of the struct |
| a path from the file is counted from the current folder | depends on where it is run | from the folder of the file itself |
| `~` in a value | not expanded | expand it yourself or refuse |
| unclear where a value came from | hours of searching | a `config show` command with the source ([exercise 3](exercises.en.md)) |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [Rust: I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)

## Sources

- [directories: ProjectDirs](https://docs.rs/directories/latest/directories/struct.ProjectDirs.html)
- [XDG Base Directory Specification](https://specifications.freedesktop.org/basedir-spec/latest/)
- [serde: container attributes](https://serde.rs/container-attrs.html)
