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
updated: 2026-12-08
---

# 05 · Error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Result, ? and panics.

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
