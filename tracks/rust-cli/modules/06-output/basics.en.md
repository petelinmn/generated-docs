---
title: "06 · Output: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Output: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [files and streams](../03-files-and-streams/overview.en.md), [stdout and stderr](../01-first-tool/overview.en.md) · **Time:** ~50 min

## What this module is about

The list of products is printed as a beautiful table with euros and color. The manager is pleased, and the script that took the second column yesterday has broken. After the module the reader can:

- find out who reads the output;
- color text so that the color does not get into a file;
- give data in JSON.

## The model: a shop window and a warehouse

In the window a product stands beautifully: lighting, price tags, free space. In the warehouse there are boxes with codes of the same shape, for a loader to take. The product is the same. A **terminal** is the window: alignment, color, rounding. A **pipe or a file** is the warehouse: one record per line, exact numbers, no decorations. `is_terminal()` tells who is behind the door.

```mermaid
flowchart LR
  D["data"] --> Q{"is stdout a terminal?"}
  Q -->|yes| H["alignment, color, 2.50 EUR"]
  Q -->|no| M["tea → tab → 250"]
  D -->|"--format json"| J["JSON: always the same"]
```

## Who reads

In the example from the overview the first command is run through `script`: it imitates a terminal. The second one went to `cat`, and the program printed tab-separated fields and the price in cents. `{name:<10}` pads to ten characters on the left, `{:>8.2}` on the right, two digits after the point.

## Color

Color is invisible **escape sequences** inside the text: a terminal executes them, a file keeps them as garbage. The `anstream` crate replaces `println!` with a version that removes them when the reader is not a terminal:

```rust
use std::io::Write;

use anstream::{eprintln, println};
use anstyle::{AnsiColor, Style};

const GOOD: Style = AnsiColor::Green.on_default();
const BAD: Style = AnsiColor::Red.on_default().bold();

fn main() {
    println!("{GOOD}in stock{GOOD:#} tea");
    eprintln!("{BAD}error:{BAD:#} no lamp");
    anstream::stdout().flush().unwrap();
}
```

```text
$ script -qc shop /dev/null | tr -d '\r' | cat -v
^[[32min stock^[[0m tea
^[[1m^[[31merror:^[[0m no lamp
$ shop | cat -v
error: no lamp
in stock tea
$ NO_COLOR=1 script -qc shop /dev/null | tr -d '\r' | cat -v
in stock tea
error: no lamp
$ CLICOLOR_FORCE=1 shop 2> /dev/null | cat -v
^[[32min stock^[[0m tea
```

`^[[32m` is "green", `^[[0m` is "reset"; `cat -v` made them visible. The **`NO_COLOR`** variable with any nonempty value turns color off, a common convention. `{GOOD:#}` is the closing code of the style.

Color complements a word and does not replace it: "error:" is clear without red too.

## Formats for scripts

Automatic switching is not enough: a script needs a format that will never change.

```rust
use std::io::{self, Write};

use clap::{Parser, ValueEnum};
use serde::Serialize;

#[derive(Serialize)]
struct Product {
    id: u32,
    name: &'static str,
    price_cents: u32,
}

#[derive(Clone, Copy, ValueEnum)]
enum Format {
    Table,
    Json,
    Jsonl,
}

#[derive(Parser)]
struct Cli {
    #[arg(long, value_enum, default_value_t = Format::Table)]
    format: Format,
}

fn main() -> anyhow::Result<()> {
    let products = [
        Product { id: 1, name: "tea", price_cents: 250 },
        Product { id: 2, name: "lamp", price_cents: 1999 },
    ];
    let mut out = io::BufWriter::new(io::stdout().lock());
    match Cli::parse().format {
        Format::Table => {
            writeln!(out, "{:>3}  {:<8}{:>8}", "ID", "NAME", "PRICE")?;
            for p in &products {
                writeln!(out, "{:>3}  {:<8}{:>8.2}", p.id, p.name, f64::from(p.price_cents) / 100.0)?;
            }
        }
        Format::Json => {
            serde_json::to_writer_pretty(&mut out, &products)?;
            writeln!(out)?;
        }
        Format::Jsonl => {
            for p in &products {
                serde_json::to_writer(&mut out, p)?;
                writeln!(out)?;
            }
        }
    }
    out.flush()?;
    Ok(())
}
```

```text
$ shop
 ID  NAME       PRICE
  1  tea         2.50
  2  lamp       19.99
$ shop --format json
[
  {
    "id": 1,
    "name": "tea",
    "price_cents": 250
  },
  {
    "id": 2,
    "name": "lamp",
    "price_cents": 1999
  }
]
$ shop --format jsonl | grep lamp
{"id":2,"name":"lamp","price_cents":1999}
```

- **JSON** is one document; `jq` and any language parse it.
- **JSON Lines** is an object per line: it can be processed as it arrives and filtered with `grep`.
- Money is in whole cents, the name of the field tells the units.

Fields printed once cannot be renamed: somebody already reads them.

## When to use it

**Suitable:** any tool with a result of several fields.

**Not suitable, take something else:**

- one value → just print it as a line;
- a screen that updates and reacts to keys → [ratatui](../09-tui/overview.en.md);
- a log of a service → the `tracing` crate with its own format.

| Format | A person | `grep`, `awk` | `jq`, programs | In parts |
|---|---|---|---|---|
| a table | convenient | fragile | no | depends on the width |
| TSV | bearable | convenient | possible | yes |
| JSON | bearable | inconvenient | convenient | no |
| JSON Lines | bad | possible | convenient | yes |

## Try it yourself

<details>
<summary>Run `shop | less` with color through `anstream`. Why did it disappear and how to get it back?</summary>


`less` is not a terminal for the program. `CLICOLOR_FORCE=1 shop | less -R` forces coloring and showing it.


</details>

<details>
<summary>Replace `price_cents` with the number `2.5`. Why is it worse?</summary>


Fractional numbers are binary: addition gives `0.30000000000000004`. Cents are exact.


</details>

<details>
<summary>Print `{:<8}` for the word "お茶". Is the table even?</summary>


No: a character takes two columns but counts as one. See [advanced](advanced.en.md).


</details>

## Beginner mistakes

- ❌ Control codes right in `println!` → ✅ `anstream`: they will not be in a file.
- ❌ `Done!` to stdout after the data → ✅ stderr.
- ❌ `println!("{:?}", products)` as a format for scripts → ✅ JSON: the form of `Debug` is not promised.
- ❌ An error in JSON mode mixed with the data → ✅ stderr and the exit code.

## Summary

- The screen gets beauty, the pipe gets stable data.
- Color removes itself, `NO_COLOR` is respected.
- A format for scripts is a promise.

**Next:** the tool runs other programs and hears `Ctrl+C`, see [module 07](../07-processes-and-signals/overview.en.md).

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [09 · An interface in the terminal](../09-tui/overview.en.md)

## Sources

- [std: IsTerminal](https://doc.rust-lang.org/std/io/trait.IsTerminal.html)
- [anstream](https://docs.rs/anstream/latest/anstream/)
- [NO_COLOR](https://no-color.org/)
- [JSON Lines](https://jsonlines.org/)
