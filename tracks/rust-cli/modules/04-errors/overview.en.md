---
title: "04 · Errors for the user"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 04-errors
part: 1
levels: [1, 2, 3, 4]
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Errors for the user

🌐 [Русский](overview.ru.md) · **English**

> A good message answers three questions: what failed, why, and what to do.

## In brief

The module is about the last thing a user sees on a failure: the message and the exit code. The tools are `anyhow` for the program and `thiserror` for kinds of errors.

## Key ideas

- An error without context ("No such file") is useless: name the file and the action.
- `anyhow::Result` accepts any error, `.with_context(…)` adds a layer of explanation.
- `{error:#}` prints the whole chain of causes in one line.
- Your own kinds of errors (`thiserror`) are needed when code decides by them what to do.
- A panic is a mistake of the programmer, not of the user.

## Minimal example

```rust
use anyhow::{Context, Result};

fn load(path: &str) -> Result<Vec<String>> {
    let text = std::fs::read_to_string(path)
        .with_context(|| format!("cannot read the catalog {path}"))?;
    serde_json::from_str(&text).with_context(|| format!("the catalog {path} is damaged"))
}

fn main() -> Result<()> {
    println!("{}", load("catalog.json")?.len());
    Ok(())
}
```

```text
$ shop
Error: cannot read the catalog catalog.json

Caused by:
    No such file or directory (os error 2)
$ echo "code: $?"
code: 1
$ echo '["tea",' > catalog.json
$ shop
Error: the catalog catalog.json is damaged

Caused by:
    EOF while parsing a value at line 2 column 0
```

## When to use it and when not

| Task | Choice |
|---|---|
| a tool as a whole | `anyhow` |
| a library, different exit codes | `thiserror` |
| an error in the text of a user's file | `miette`, `ariadne` |
| an impossible state | `panic!`, `expect` with an explanation |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what the user needs, anyhow, context, the chain of causes |
| [2. Advanced](advanced.en.md) | thiserror, exit codes by kinds of errors, several errors at once |
| [3. Expert](expert.en.md) | how anyhow works, backtraces, panics, places in a file, a review, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 04-errors level 5` |
| 6. Tests | not created yet — `/learn rust-cli 04-errors level 6` |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)
