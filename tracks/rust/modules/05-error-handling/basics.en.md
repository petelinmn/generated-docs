---
title: "05 · Error handling: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-24
---

# 05 · Error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Any real program meets failures: a file is missing, a number is wrong, the network is unavailable. In [module 03](../03-structs-enums-and-patterns/basics.en.md) the absence of a value was expressed with `Option` and now a way is needed to say why an operation failed. Rust has no exceptions: an error is an ordinary value of the type `Result`. By the end of the module the reader can:

- return and parse `Result<T, E>`;
- propagate errors with the `?` operator;
- tell an error that is handled from a panic that reports a bug;
- describe a custom error type and use `Box<dyn Error>`.

## The model: two envelopes

**`Result<T, E>`** is an enum of two variants: `Ok(value)` and `Err(error)`. An analogy: the answer arrives in one of two envelopes — "done" or "failed because…" — and until the envelope is opened the contents are out of reach. The compiler warns if a result is ignored. The **`?` operator** is a shortcut: if there is an `Err` inside the function returns it to the caller at once and otherwise yields the value. A **panic (`panic!`)** is an emergency stop of a thread for broken assumptions (a bug in the code): `unwrap` on `None`, an index out of range, `assert!`. An expected failure (no file, bad input) is a `Result` and not a panic.

```mermaid
flowchart LR
  F["fn parse() -> Result&lt;u16, Error&gt;"] -->|"Ok(8080)"| OK["continue"]
  F -->|"Err(e)"| Q{"? operator"}
  Q -->|"return Err(e)"| CALLER["caller decides"]
  P["panic!"] -.->|"bug: unwinds the thread"| X["exit with non-zero"]
```

## Result

```rust
fn parse_age(text: &str) -> Result<u32, String> {
    match text.trim().parse::<u32>() {
        Ok(n) if n <= 150 => Ok(n),
        Ok(n) => Err(format!("{n} is too old")),
        Err(e) => Err(format!("{text:?}: {e}")),
    }
}

fn main() {
    for input in ["30", "200", "abc", ""] {
        match parse_age(input) {
            Ok(age) => println!("age {age}"),
            Err(msg) => println!("error: {msg}"),
        }
    }
}
```

```text
age 30
error: 200 is too old
error: "abc": invalid digit found in string
error: "": cannot parse integer from empty string
```

If a result is ignored, the compiler warns:

```rust
use std::fs;

fn main() {
    fs::remove_file("no-such-file"); // the Result is silently lost
    println!("done");
}
```

```text
warning: unused `Result` that must be used
 --> main.rs:4:5
  |
4 |     fs::remove_file("no-such-file"); // the Result is silently lost
  |     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this `Result` may be an `Err` variant, which should be handled
  = note: `#[warn(unused_must_use)]` (part of `#[warn(unused)]`) on by default
help: use `let _ = ...` to ignore the resulting value
  |
4 |     let _ = fs::remove_file("no-such-file"); // the Result is silently lost
  |     +++++++

warning: 1 warning emitted
done
```

## The ? operator

```rust
use std::num::ParseIntError;

fn sum(a: &str, b: &str) -> Result<i64, ParseIntError> {
    let x: i64 = a.parse()?; // on Err: return it right away
    let y: i64 = b.parse()?;
    Ok(x + y)
}

fn main() {
    println!("{:?}", sum("2", "3"));
    println!("{:?}", sum("2", "x"));
}
```

```text
Ok(5)
Err(ParseIntError { kind: InvalidDigit })
```

## panic

```rust
fn average(values: &[u32]) -> u32 {
    assert!(!values.is_empty(), "average of an empty slice");
    values.iter().sum::<u32>() / values.len() as u32
}

fn main() {
    println!("{}", average(&[2, 4]));
    println!("{}", average(&[]));
}
```

```text
3

thread 'main' panicked at main.rs:2:5:
average of an empty slice
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

A panic unwinds the stack and ends the thread; on the main thread, the whole program. It is not how to report an expected failure.

## Result from main

```rust
use std::num::ParseIntError;

fn main() -> Result<(), ParseIntError> {
    let port: u16 = "http".parse()?;
    println!("{port}");
    Ok(())
}
```

```text
Error: ParseIntError { kind: InvalidDigit }
```

The error is printed in `Debug` form and the program exits non-zero. For end users handle the error and print a readable message.

## A scenario: a custom error type

`Result<T, String>` suits an example but the caller cannot tell the kinds of errors apart. Real code introduces an enum of errors, implements `Display` and `Error` for it and the `?` operator combines errors of different kinds.

```rust
use std::fmt;
use std::num::ParseIntError;

#[derive(Debug)]
enum ConfigError {
    Missing(&'static str),
    BadNumber { key: &'static str, source: ParseIntError },
    OutOfRange(u32),
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        match self {
            ConfigError::Missing(key) => write!(f, "missing key `{key}`"),
            ConfigError::BadNumber { key, source } => write!(f, "`{key}` is not a number: {source}"),
            ConfigError::OutOfRange(n) => write!(f, "{n} is outside 1..=65535"),
        }
    }
}

impl std::error::Error for ConfigError {
    fn source(&self) -> Option<&(dyn std::error::Error + 'static)> {
        match self {
            ConfigError::BadNumber { source, .. } => Some(source),
            _ => None,
        }
    }
}

fn parse_port(raw: Option<&str>) -> Result<u16, ConfigError> {
    let text = raw.ok_or(ConfigError::Missing("port"))?;
    let n: u32 = text
        .parse()
        .map_err(|source| ConfigError::BadNumber { key: "port", source })?;
    u16::try_from(n).ok().filter(|p| *p > 0).ok_or(ConfigError::OutOfRange(n))
}

// Box<dyn Error> accepts any error type through `?`.
fn run(raw: Option<&str>) -> Result<String, Box<dyn std::error::Error>> {
    let port = parse_port(raw)?;
    Ok(format!("listening on :{port}"))
}

fn main() {
    for raw in [Some("8080"), None, Some("http"), Some("70000")] {
        match run(raw) {
            Ok(msg) => println!("{msg}"),
            Err(e) => println!("error: {e} (cause: {:?})", e.source().map(|s| s.to_string())),
        }
    }
}
```

```text
listening on :8080
error: missing key `port` (cause: None)
error: `port` is not a number: invalid digit found in string (cause: Some("invalid digit found in string"))
error: 70000 is outside 1..=65535 (cause: None)
```

### Walkthrough

- `ConfigError` is an enum: the caller parses it with `match` and the compiler checks completeness. The variant `BadNumber` keeps the original `ParseIntError` in the field `source`.
- `Display` sets the message for a human and `Error::source` a link to the cause: the last output lines print `cause: Some("invalid digit found in string")` only for `BadNumber`.
- `ok_or` turns an `Option` into a `Result`, `map_err` wraps a foreign error in your own; the `?` operator returns the `Err` from the function.
- `Box<dyn Error>` in `run` accepts through `?` any error that implements `Error` and is convenient in applications; libraries prefer their own enum so that the caller can parse it. The implementation of `Display` and `Error` is usually derived by the crate `thiserror` and context in applications is added by `anyhow` (they were not run in the checking environment: ⚠️ see "Sources").

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an expected failure (input, a file, a network) | `Result<T, E>` | `panic!` |
| a value may be absent without a reason | `Option<T>` | `Result` |
| propagate an error to the caller | the `?` operator | nested `match` |
| a library with parseable errors | a custom error `enum` (`thiserror`) | `Box<dyn Error>` |
| an application where context matters | `anyhow::Result` or `Box<dyn Error>` | `String` as an error |
| an invariant is violated (a bug) | `assert!`, `panic!` | `Result` |

Comparison with analogues: `Result` with `?` replaces the exceptions of [C#](../../../csharp/modules/08-exceptions/overview.en.md): the path of an error is visible in the signature and skipping handling is harder. Compared with [Go](../../../golang/modules/05-errors/basics.en.md) there is no repetitive `if err != nil`: `?` does it and the error type is an enum which the compiler checks for completeness. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `"x".parse::<i64>()` return and how is its result used with `?`?
2. What happens with `fn main() -> Result<(), ParseIntError>` if `?` got an `Err` inside?
3. What is the difference between `unwrap()` on `None` and returning an `Err`?

<details>
<summary>Answers</summary>

1. `Err(ParseIntError { kind: InvalidDigit })`; `?` returns it from the function if the signature allows (`Result<_, ParseIntError>` or a type the error converts to through `From`).
2. The program prints `Error: ParseIntError { kind: InvalidDigit }` in the `Debug` form and exits with a non-zero code; for users it is better to handle the error and print a readable message.
3. `unwrap()` on `None` causes a panic — an emergency stop of the thread which is appropriate for bugs; an `Err` is returned to the caller who decides what to do: retry, fix or report.

</details>

## Summary

- `Result<T, E>` is `Ok` or `Err`; the compiler does not let a result be ignored without a warning.
- `?` returns the `Err` from the function and converts it through `From`; it works for `Option` too.
- A panic is for bugs and broken assumptions and expected failures are a `Result`.
- `main` can return a `Result`: the error is printed in the `Debug` form and the exit code is non-zero.
- A custom error is an enum with `Display` and `Error`; `Box<dyn Error>` is convenient in applications.

**Next:** how to lay out code in modules and crates — visibility, `use`, dependencies — in [module 06](../06-modules-and-crates/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Structs, enums and patterns](../../modules/03-structs-enums-and-patterns/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [The Book: error handling](https://doc.rust-lang.org/book/ch09-00-error-handling.html)
- [std::result](https://doc.rust-lang.org/std/result/)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html)
- [std::panic](https://doc.rust-lang.org/std/panic/)
- [thiserror](https://docs.rs/thiserror/2.0.21/thiserror/)
- [anyhow](https://docs.rs/anyhow/1.0.105/anyhow/)
