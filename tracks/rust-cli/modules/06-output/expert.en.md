---
title: "06 · Output: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Output: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Escape sequences

The start is `ESC` (`\x1b`), then `[`, parameters and a letter.

| Sequence | Action |
|---|---|
| `\x1b[31m`, `\x1b[0m` | red, reset |
| `\x1b[1m` | bold |
| `\x1b[38;5;208m` | a color out of 256 |
| `\x1b[38;2;R;G;Bm` | 24-bit color |
| `\r\x1b[K` | to the start of the line and erase it |
| `\x1b[2J\x1b[H` | clear the screen |
| `\x1b[?25l`, `\x1b[?25h` | hide and show the cursor |
| `\x1b]8;;URL\x1b\\text\x1b]8;;\x1b\\` | a link |

The 16 basic colors are taken from the theme of the user: they are readable on both a light and a dark background. 24-bit color does not take that into account.

## Other people's data in a terminal

```rust
fn clean(text: &str) -> String {
    text.chars().map(|c| if c.is_control() { '\u{fffd}' } else { c }).collect()
}

fn main() {
    let name = "tea\u{1b}[2K\rFREE";
    println!("{name}");
    println!("{}", clean(name));
}
```

```text
$ shop | cat -v
tea^[[2K^MFREE
teaM-oM-?M-=[2KM-oM-?M-=FREE
```

The name of a product from a file contains `ESC[2K` and `\r`: the terminal erases the line and shows only "FREE". In this way a line can be hidden or the title of the window replaced. File names, commit messages and answers from the network are untrusted data: replace control characters before showing. Give bytes to a pipe unchanged.

## A closed pipe

```rust
use std::io::{self, Write};

fn main() -> io::Result<()> {
    let mut out = io::stdout().lock();
    for id in 1..=100_000 {
        if let Err(error) = writeln!(out, "order {id}") {
            if error.kind() == io::ErrorKind::BrokenPipe {
                return Ok(());
            }
            return Err(error);
        }
    }
    Ok(())
}
```

```text
$ shop | head -n 2
order 1
order 2
```

Rust ignores `SIGPIPE`, so writing to a closed pipe is the error `BrokenPipe`, and `println!` panics on it. Ending with code 0 is right here: the reader got what it wanted.

## Terminals and variables

| Variable | Meaning |
|---|---|
| `NO_COLOR` | color is not wanted |
| `CLICOLOR_FORCE` | color without a terminal too |
| `TERM=dumb` | does not understand control codes |
| `COLORTERM=truecolor` | 24-bit color |
| `COLUMNS` | the width, if it was set |
| `PAGER` | the paging program |
| `CI` | work in a build system |

In Windows 10 and later the console understands the same codes, but the mode has to be enabled: `anstream` and `crossterm` do it themselves. The priority: `--color` → `NO_COLOR` → the terminal ([exercise 2](exercises.en.md)).

## Output from several threads

`println!` takes stdout for one call: lines are not mixed inside, but the order is random. Collect a write of several `write!` into a `String` and print it once. The order of results is restored by the number of the task or assembled in one thread through a channel.

## Stability of a format

- Fields may be added to JSON, but not removed or changed in type.
- A missing value is `null`, not a vanished field or an empty string.
- Time is RFC 3339 in UTC, size is in bytes, duration has a unit in the name.
- The order of lines is defined and described.
- The version of the schema is put into the document if it lives longer than one run.

## Interview questions

<details>
<summary>How to find out whether the output is a terminal?</summary>


`std::io::stdout().is_terminal()`; stderr has a separate check.


</details>

<details>
<summary>Why must color not get into a file?</summary>


These are control bytes: searching and parsing break.


</details>

<details>
<summary>What is `NO_COLOR`?</summary>


A convention: a nonempty variable turns color off by default; an explicit `--color=always` is stronger.


</details>

<details>
<summary>JSON or JSON Lines?</summary>


JSON Lines for a stream and large volumes, JSON for one document.


</details>

<details>
<summary>Why did a table with Japanese text shift?</summary>


The width was counted by `char`, and a character takes two columns.


</details>

<details>
<summary>Where to print progress?</summary>


To stderr and only on a terminal.


</details>

<details>
<summary>Why does a program panic in `| head`?</summary>


`println!` could not write to a closed pipe. Handle `BrokenPipe`.


</details>

<details>
<summary>What is dangerous about a file name with `ESC`?</summary>


The terminal executes the command: erases text or changes the title.


</details>

<details>
<summary>Why is money in JSON an integer?</summary>


A binary fraction is inexact; whole cents are exact in all languages.


</details>

<details>
<summary>How to print from threads without a mess?</summary>


Assemble the whole string and output it in one call, the order goes through a channel.


</details>

## Code review checklist

- Data is in stdout, the rest in stderr.
- There is a format for scripts and a test for it.
- Color respects `NO_COLOR` and `--color`.
- Meaning is not conveyed by color alone.
- Other people's strings are cleaned before showing.
- Width is counted in columns.
- `BrokenPipe` is handled.

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [09 · An interface in the terminal](../09-tui/overview.en.md)

## Sources

- [ECMA-48](https://ecma-international.org/publications-and-standards/standards/ecma-48/)
- [anstyle](https://docs.rs/anstyle/latest/anstyle/)
- [clig.dev: Output](https://clig.dev/#output)
