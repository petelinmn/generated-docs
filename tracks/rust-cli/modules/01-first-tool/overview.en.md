---
title: "01 · The first tool"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 01-first-tool
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · The first tool

🌐 [Русский](overview.ru.md) · **English**

> A command-line tool receives arguments, writes the result to stdout, messages to stderr and ends with an exit code. This is enough to fit into any script.

## In brief

The module is about the contract between a program and a shell: how to read arguments, where to write and how to report success or failure.

## Key ideas

- `std::env::args()` gives strings; the first is the name of the program itself.
- The result goes to stdout (`println!`), everything else to stderr (`eprintln!`).
- Code 0 is success, 1 a failure, 2 a wrong call.
- `main` can return an `ExitCode` or a `Result`.
- A panic is a sign of a bug in the program, not a way to talk to the user.

## Minimal example

```rust
use std::process::ExitCode;

fn main() -> ExitCode {
    let Some(name) = std::env::args().nth(1) else {
        eprintln!("usage: shop <product>");
        return ExitCode::from(2);
    };
    println!("looking for {name}");
    ExitCode::SUCCESS
}
```

```text
$ shop tea
looking for tea
$ shop
usage: shop <product>
$ echo "exit code: $?"
exit code: 2
```

## When to use it and when not

| Task | Choice |
|---|---|
| a tool for other people, speed, one file without dependencies | Rust |
| five commands in a row | a shell script |
| one-off data processing | Python |
| more than two or three arguments | Rust with [clap](../02-clap/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | arguments, stdout and stderr, the exit code |
| [2. Advanced](advanced.en.md) | `ExitCode`, non-text arguments, a terminal or a pipe |
| [3. Expert](expert.en.md) | command line conventions, a parser of your own, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 01-first-tool level 5` |
| 6. Tests | not created yet — `/learn rust-cli 01-first-tool level 6` |

## Related materials

- [Rust: basics and Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)
- [Linux](../../../linux/overview.en.md)
