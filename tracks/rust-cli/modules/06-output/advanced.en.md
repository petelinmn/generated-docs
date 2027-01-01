---
title: "06 · Output: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Output: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Progress

```rust
use std::{thread, time::Duration};

use indicatif::{ProgressBar, ProgressStyle};

fn main() {
    let bar = ProgressBar::new(50).with_style(
        ProgressStyle::with_template("{msg} [{bar:20}] {pos}/{len} {eta}").unwrap().progress_chars("=> "),
    );
    bar.set_message("importing");
    for id in 1..=50 {
        if id == 20 {
            bar.println("warning: order 20 has no address");
        }
        thread::sleep(Duration::from_millis(5));
        bar.inc(1);
    }
    bar.finish_and_clear();
    println!("imported 50 orders");
}
```

```text
$ shop 2> progress.txt
imported 50 orders
$ wc -c < progress.txt
0
```

The bar is drawn to stderr and only on a terminal: not a byte got into the file, and the warning through `bar.println` disappeared with it. If a message matters without a terminal too, print it through `bar.suspend(|| eprintln!(…))`. The updates are limited to about twenty frames per second, so `inc` can be called often. If the amount is unknown, take `ProgressBar::new_spinner()`.

## The width of text

```rust
use unicode_width::UnicodeWidthStr;

fn pad(text: &str, width: usize) -> String {
    format!("{text}{}", " ".repeat(width.saturating_sub(text.width())))
}

fn main() {
    for name in ["tea", "чай", "お茶", "cafe\u{301}"] {
        println!("bytes {:>2}, chars {}, columns {}", name.len(), name.chars().count(), name.width());
    }
    for name in ["tea", "お茶"] {
        println!("|{name:<6}| |{}|", pad(name, 6));
    }
}
```

```text
$ shop
bytes  3, chars 3, columns 3
bytes  6, chars 3, columns 3
bytes  6, chars 2, columns 4
bytes  6, chars 5, columns 4
|tea   | |tea   |
|お茶    | |お茶  |
```

Rust formatting pads by the number of `char`, and a terminal shows columns. A hieroglyph takes two, an accent mark zero. The `unicode-width` crate counts columns.

## A table that fits

```rust
use comfy_table::{CellAlignment, ContentArrangement, Table, presets::UTF8_HORIZONTAL_ONLY};

fn main() {
    let mut table = Table::new();
    table
        .load_style(UTF8_HORIZONTAL_ONLY)
        .set_content_arrangement(ContentArrangement::Dynamic)
        .set_width(44)
        .set_header(["product", "price", "description"])
        .add_row(["tea", "2.50", "black tea from the south of India, 100 g"])
        .add_row(["お茶", "12.00", "green"]);
    table.column_mut(1).unwrap().set_cell_alignment(CellAlignment::Right);
    println!("{table}");
}
```

```text
$ shop
────────────────────────────────────────────
 product   price   description              
════════════════════════════════════════════
 tea        2.50   black tea from the south 
                   of India, 100 g          
────────────────────────────────────────────
 お茶      12.00   green                    
────────────────────────────────────────────
```

`comfy-table` wraps text inside cells and finds out the width of the terminal. A table is not used for scripts.

## Paging

```rust
use std::{
    env,
    io::{self, IsTerminal, Write},
    process::{Command, Stdio},
};

fn show(text: &str) -> io::Result<()> {
    if !io::stdout().is_terminal() {
        return io::stdout().write_all(text.as_bytes());
    }
    let pager = env::var("PAGER").unwrap_or_else(|_| "less".to_string());
    let mut child = match Command::new(&pager).env("LESS", "FRX").stdin(Stdio::piped()).spawn() {
        Ok(child) => child,
        Err(_) => return io::stdout().write_all(text.as_bytes()),
    };
    let result = child.stdin.take().expect("piped").write_all(text.as_bytes());
    child.wait()?;
    match result {
        Err(error) if error.kind() == io::ErrorKind::BrokenPipe => Ok(()),
        other => other,
    }
}

fn main() -> io::Result<()> {
    let report: String = (1..=100).map(|id| format!("order {id}\n")).collect();
    show(&report)
}
```

```text
$ shop | tail -n 1
order 100
$ PAGER="wc" script -qc shop /dev/null | tr -d '\r'
    100     200     892
```

git behaves this way: a long result opens in `less`. `LESS=FRX` means do not open if everything fits (`F`), show color (`R`), do not clear the screen (`X`). If `PAGER` did not start, the text is printed directly. Leaving `less` before the end closes the pipe, and this is not an error.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a progress bar in stdout | garbage in the data | stderr |
| `println!` with a live bar | a torn screen | `bar.println`, `suspend` |
| the output changes with the terminal width in a script | random failures | a fixed format without a terminal |
| only color distinguishes an error | not visible to some people | a word or a sign |

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [09 · An interface in the terminal](../09-tui/overview.en.md)

## Sources

- [indicatif](https://docs.rs/indicatif/latest/indicatif/)
- [unicode-width](https://docs.rs/unicode-width/latest/unicode_width/)
- [comfy-table](https://docs.rs/comfy-table/latest/comfy_table/)
