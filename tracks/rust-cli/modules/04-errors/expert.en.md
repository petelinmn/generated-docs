---
title: "04 · Errors for the user: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# 04 · Errors for the user: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~50 min

## How anyhow::Error is built

It is one pointer to the heap, where a table of functions, a call stack and the error itself lie; so `Result<(), anyhow::Error>` takes one machine word. The conversion works for everything that is `Error + Send + Sync + 'static`. `anyhow::Error` itself does **not** implement the `Error` trait: otherwise `From<E: Error>` would overlap with `From<T> for T`. Hence the difficulties where `impl Error` is required.

| Format | What it prints |
|---|---|
| `{}` | the top layer |
| `{:#}` | the layers through `: ` |
| `{:?}` | the top layer, `Caused by`, the call stack |
| `{:#?}` | the structure like `derive(Debug)` |

## The call stack

```rust
use anyhow::{Result, anyhow};

fn find(name: &str) -> Result<u32> {
    Err(anyhow!("no product {name:?}"))
}

fn main() {
    let error = find("lamp").unwrap_err();
    println!("{error}");
    println!("{:?}", error.backtrace().status());
}
```

```text
$ shop
no product "lamp"
Disabled
$ RUST_BACKTRACE=1 shop
no product "lamp"
Captured
$ RUST_BACKTRACE=1 RUST_LIB_BACKTRACE=0 shop
no product "lamp"
Disabled
```

`anyhow` remembers the stack when the error is created if `RUST_BACKTRACE` is enabled. `RUST_LIB_BACKTRACE=0` leaves the stack to panics only. The stack is not shown to the user; function names exist until the symbols are removed from the file (`strip`, [module 11](../11-distribution/overview.en.md)).

## A panic with a human face

```rust
fn main() {
    std::panic::set_hook(Box::new(|info| {
        let place = info.location().map_or("?".to_string(), |l| format!("{}:{}", l.file(), l.line()));
        eprintln!("shop: internal error at {place}: this is a bug, please report it");
        eprintln!("details: {}", info.payload_as_str().unwrap_or("unknown"));
    }));
    let prices: Vec<u32> = Vec::new();
    println!("{}", prices[0]);
}
```

```text
$ shop
shop: internal error at src/main.rs:8: this is a bug, please report it
details: index out of bounds: the len is 0 but the index is 0
$ echo "code: $?"
code: 101
```

The hook changes the message but not the code 101 and not the unwinding itself. The `human-panic` crate saves a report to a file. With `panic = "abort"` the process ends with the `SIGABRT` signal, and destructors do not run.

## An error with a place in the text

For files written by a person, show the place:

```rust
use miette::{Diagnostic, NamedSource, SourceSpan};
use thiserror::Error;

#[derive(Debug, Error, Diagnostic)]
#[error("wrong price")]
#[diagnostic(help("the price is a whole number of cents"))]
struct PriceError {
    #[source_code]
    text: NamedSource<String>,
    #[label("expected a number")]
    place: SourceSpan,
}

fn main() -> miette::Result<()> {
    let text = "tea,250\nlamp,abc\n";
    let start = text.find("abc").unwrap();
    Err(PriceError {
        text: NamedSource::new("orders.csv", text.to_string()),
        place: (start, 3).into(),
    })?
}
```

```text
$ shop 2>&1 | cat
Error:   × wrong price
   ╭─[orders.csv:2:6]
 1 │ tea,250
 2 │ lamp,abc
   ·      ─┬─
   ·       ╰── expected a number
   ╰────
  help: the price is a whole number of cents
```

The `miette` crate (the `fancy` feature draws frames and color) takes the text, a span and a hint. The span is measured in bytes.

## A code review example

The change: "count the sum of orders from a file".

```rust
use std::fs;

fn total(path: &str) -> u32 {
    let text = fs::read_to_string(path).unwrap();
    text.lines()
        .filter_map(|line| line.split_once(',')?.1.parse::<u32>().ok())
        .sum()
}

fn main() {
    let path = std::env::args().nth(1).expect("no path");
    println!("Error reading? total = {}", total(&path));
}
```

Comments:

1. **Critical.** `filter_map(… .ok())` silently throws away lines with an error: the sum is wrong, and nobody finds out.
2. **Important.** `unwrap()` on reading a file: a panic and code 101 instead of a message.
3. **Important.** `sum()` for `u32` panics on an overflow in a debug build and gives a wrong number in a release one.
4. **Important.** The text `Error reading? total =` is glued to the result: the output cannot be passed on.
5. **Minor.** `expect("no path")` is also a panic; a usage hint is needed.

Fixed:

```rust
use std::{fs, process::ExitCode};

use anyhow::{Context, Result};

fn total(text: &str) -> Result<u32> {
    let mut total = 0u32;
    for (index, line) in text.lines().enumerate() {
        let number = index + 1;
        let (_, price) = line.split_once(',').with_context(|| format!("line {number}: no comma"))?;
        let price: u32 = price.parse().with_context(|| format!("line {number}: price {price:?}"))?;
        total = total.checked_add(price).context("the total is too large")?;
    }
    Ok(total)
}

fn run() -> Result<()> {
    let path = std::env::args().nth(1).context("specify a file: shop FILE")?;
    let text = fs::read_to_string(&path).with_context(|| format!("cannot read {path}"))?;
    println!("{}", total(&text).with_context(|| path)?);
    Ok(())
}

fn main() -> ExitCode {
    run().map_or_else(
        |error| {
            eprintln!("shop: {error:#}");
            ExitCode::FAILURE
        },
        |()| ExitCode::SUCCESS,
    )
}
```

```text
$ printf 'tea,250\nlamp,abc\n' > o.csv
$ shop o.csv
shop: o.csv: line 2: price "abc": invalid digit found in string
```

## Interview questions

<details>
<summary>`anyhow` or `thiserror`?</summary>


`anyhow` where the error is shown to a person, `thiserror` where code handles the kinds. Often together: a library on `thiserror`, `main` on `anyhow`.


</details>

<details>
<summary>How does `context` differ from `map_err`?</summary>


`context` keeps the original error as the cause; `map_err` replaces it with what the function returns.


</details>

<details>
<summary>Why is `with_context` needed if there is `context`?</summary>


The string is built lazily: the successful path does not spend time on `format!`.


</details>

<details>
<summary>What is `source()`?</summary>


A method of the `Error` trait that returns the cause; the chain is built by it.


</details>

<details>
<summary>Why does `{}` not show the cause?</summary>


By convention `Display` describes only its own layer, and `source` gives the cause. If both are done, it is printed twice.


</details>

<details>
<summary>When is `expect` appropriate?</summary>


When a failure is impossible by the logic of the program; the text explains why.


</details>

<details>
<summary>What is the code of a panic?</summary>


101; with `panic = "abort"` it is a signal.


</details>

<details>
<summary>How to tell "file not found" from other errors?</summary>


`io::Error::kind()`, through `downcast_ref` along the chain.


</details>

<details>
<summary>Why does `anyhow::Error` not implement `Error`?</summary>


Because of the overlap of `From` implementations.


</details>

<details>
<summary>What to do with an error in a destructor?</summary>


`Drop` does not return a `Result`: give an explicit method (`close`, `flush`) and call it.


</details>

## Code review checklist

- The message has the object and the action.
- The error is not swallowed: no `.ok()`, `let _ =` or `unwrap_or_default` without a reason.
- `unwrap`/`expect` only for the impossible.
- Printed once, to stderr, the code is nonzero.
- Decisions are made by the kind, not by the text.
- The stack and `Debug` are not shown to the user.
- There are no secrets in the message.

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Rust: error handling](../../../rust/modules/05-error-handling/overview.en.md)

## Sources

- [anyhow: Error](https://docs.rs/anyhow/latest/anyhow/struct.Error.html)
- [std: panic::set_hook](https://doc.rust-lang.org/std/panic/fn.set_hook.html)
- [miette](https://docs.rs/miette/latest/miette/)
