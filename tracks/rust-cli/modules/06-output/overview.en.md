---
title: "06 · Output"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 06-output
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Output

🌐 [Русский](overview.ru.md) · **English**

> Output has two readers: a person at the screen and a program behind a pipe. To each their own.

## In brief

The module is about what to print: alignment and color for a person, a stable format for a script, progress that spoils nothing.

## Key ideas

- `is_terminal()` answers who reads: a screen or a program.
- Color goes only to a screen and respects `NO_COLOR`.
- Scripts get JSON or tab-separated fields, and this is a public interface.
- Progress and messages go to stderr.
- The width of a word on the screen is not equal to the number of bytes or characters.

## Minimal example

```rust
use std::io::{self, IsTerminal, Write};

fn main() -> io::Result<()> {
    let products = [("tea", 250), ("teapot", 4000)];
    let mut out = io::stdout().lock();
    let person = out.is_terminal();
    for (name, price) in products {
        if person {
            writeln!(out, "{name:<10}{:>8.2} EUR", f64::from(price) / 100.0)?;
        } else {
            writeln!(out, "{name}\t{price}")?;
        }
    }
    Ok(())
}
```

```text
$ script -qc shop /dev/null | tr -d '\r'
tea           2.50 EUR
teapot       40.00 EUR
$ shop | cat
tea	250
teapot	4000
```

## When to use it and when not

| Task | Choice |
|---|---|
| show a list to a person | alignment, a table |
| pass data on | JSON, JSON Lines, TSV |
| long work | a progress bar |
| a constantly changing screen | [an interface in the terminal](../09-tui/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | output for a person and for a script, color, a table, JSON |
| [2. Advanced](advanced.en.md) | progress, text width, paging, logging |
| [3. Expert](expert.en.md) | control codes, safety, portability, streams, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 06-output level 5` |
| 6. Tests | not created yet — `/learn rust-cli 06-output level 6` |

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [09 · An interface in the terminal](../09-tui/overview.en.md)
