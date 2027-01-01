---
title: "04 · Errors for the user: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Errors for the user: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [files and streams](../03-files-and-streams/overview.en.md), [errors in Rust](../../../rust/modules/05-error-handling/overview.en.md) · **Time:** ~50 min

## What this module is about

The tool reads files and arguments, and all of that fails. `?` from the [previous module](../03-files-and-streams/overview.en.md) honestly passes the error up, and the user sees this:

```rust
fn main() -> Result<(), Box<dyn std::error::Error>> {
    let text = std::fs::read_to_string("catalog.json")?;
    let products: Vec<String> = serde_json::from_str(&text)?;
    println!("{}", products.len());
    Ok(())
}
```

```text
$ shop
Error: Os { code: 2, kind: NotFound, message: "No such file or directory" }
```

Which file? What to do about it? After the module the reader can:

- add context to an error;
- print the chain of causes;
- tell an error of the user from an error of the program.

## The model: notes of a courier

A parcel did not arrive. The courier writes: "the door is locked". The warehouse adds: "order 7 to Garden street 5 was not delivered". The manager: "the client did not get the teapot". Each layer knows its own part and **attaches a note** without throwing away the others. Together they give both the essence and the root cause. In Rust a note is **context**, and the pile of notes is the **chain of causes** (`source`).

```mermaid
flowchart TD
  A["main: prints the chain"] --> B["load: the catalog catalog.json was not read"]
  B --> C["std::fs: No such file or directory"]
```

## anyhow: context for any error

The `anyhow` crate (`cargo add anyhow`) gives the type `anyhow::Error`, into which `?` turns any error. The program from the overview:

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

- The top line is what failed, in the language of the task.
- `Caused by` lists the causes down to the very first.
- `with_context` takes a closure: the string is built only if an error happened.

## One line and your own errors

Returning `Err` from `main` prints the detailed form. For a tool one line with the name of the program is more usual:

```rust
use std::process::ExitCode;

use anyhow::{Context, Result, bail, ensure};

fn price(text: &str) -> Result<u32> {
    let price: u32 = text.parse().with_context(|| format!("wrong price {text:?}"))?;
    ensure!(price > 0, "the price must be positive");
    if price > 1_000_000 {
        bail!("the price {price} is too high: check the currency");
    }
    Ok(price)
}

fn run() -> Result<()> {
    let text = std::env::args().nth(1).context("specify a price, for example: shop 250")?;
    println!("price: {}", price(&text)?);
    Ok(())
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        }
    }
}
```

```text
$ shop
shop: specify a price, for example: shop 250
$ shop abc
shop: wrong price "abc": invalid digit found in string
$ shop 0
shop: the price must be positive
$ shop 2500000
shop: the price 2500000 is too high: check the currency
$ shop 250
price: 250
```

- `{error:#}` is the chain through a colon; plain `{error}` would show only the top layer.
- `bail!` returns an error at once, `ensure!` returns it if the condition is false.
- `.context(…)` works on an `Option` too: `None` becomes an error.
- Messages begin with a small letter and have no period: they are glued together.

## What to write in a message

| Bad | Good |
|---|---|
| `error` | `cannot read the catalog catalog.json: Permission denied` |
| `invalid input` | `wrong price "abc": expected a number` |
| `limit exceeded` | `the price 2500000 is too high: check the currency` |

Name the object (a file, a line, a value), the action and, if it is known, the way out.

## A panic is for your own mistakes

`unwrap()` on a missing file is the message `called Result::unwrap() on an Err value` and code 101. The user will decide that the program is broken, and will be right. A panic is appropriate where a failure means a mistake in the program itself; then `expect("…")` explains why it is impossible.

## When to use it

`anyhow` is **suitable** for any tool where the error is finally shown to a person.

**Not suitable, take something else:**

- the calling code chooses an action by the kind of error → `thiserror` ([advanced](advanced.en.md));
- a public library → your own types: `anyhow` in its signature imposes a choice;
- absence is an ordinary answer ("there is no such product") → `Option`.

| | `anyhow` | `thiserror` | `Box<dyn Error>` |
|---|---|---|---|
| For | a program | a library | a small script |
| Context | `.context` | fields of variants | none |
| Handling by kinds | `downcast_ref` | `match` | `downcast_ref` |
| Printing the chain | ready | written by you | none |

## Try it yourself

<details>
<summary>Replace `{error:#}` with `{error}`. What is lost?</summary>


The cause: `wrong price "abc"` remains without `invalid digit found in string`.


</details>

<details>
<summary>Remove `with_context` from reading the file. What does the user see?</summary>


`No such file or directory (os error 2)` without the name of the file: the standard library does not put the path into the error.


</details>

<details>
<summary>What happens if `shop -- -5` is called with a check of the price in `u32`?</summary>


`wrong price "-5": invalid digit found in string`: an unsigned type does not understand the minus. The message is right but could be better: parse an `i64` and say "the price cannot be negative".


</details>

## Beginner mistakes

- ❌ `unwrap()` on files and input → ✅ `?` with context.
- ❌ The context repeats the cause: `failed: No such file: No such file` → ✅ each layer adds its own.
- ❌ An error in stdout → ✅ `eprintln!`.
- ❌ Printing an error and returning 0 → ✅ a nonzero code.

## Summary

- A message: what, with what, why, what to do.
- `anyhow` collects the chain, `{:#}` prints it.
- A panic is not a way to report an input error.

**Next:** the path to the catalog has to be written in every command. Settings are in [module 05](../05-configuration/overview.en.md).

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)

## Sources

- [anyhow](https://docs.rs/anyhow/latest/anyhow/)
- [Command Line Applications in Rust: Nicer error reporting](https://rust-cli.github.io/book/tutorial/errors.html)
- [The Rust Programming Language: To panic! or Not](https://doc.rust-lang.org/book/ch09-03-to-panic-or-not-to-panic.html)
