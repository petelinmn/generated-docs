---
title: "07 · Testing: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 07 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

First tests.

## Unit tests

The examples here are library files; the output of the test run follows each.

```rust
pub fn slug(title: &str) -> String {
    title
        .to_lowercase()
        .split_whitespace()
        .collect::<Vec<_>>()
        .join("-")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn joins_words_with_dashes() {
        assert_eq!(slug("Hello Rust World"), "hello-rust-world");
    }

    #[test]
    fn empty_title_gives_empty_slug() {
        assert!(slug("   ").is_empty());
    }
}
```

```text

running 2 tests
test tests::empty_title_gives_empty_slug ... ok
test tests::joins_words_with_dashes ... ok

test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

`#[cfg(test)]` leaves the module out of normal builds.

## A failing test

```rust
fn double(x: i32) -> i32 {
    x + 2 // a bug
}

#[test]
fn doubles() {
    assert_eq!(double(5), 10, "input was {}", 5);
}
```

```text

running 1 test
test doubles ... FAILED

failures:

---- doubles stdout ----

thread 'doubles' panicked at lib.rs:7:5:
assertion `left == right` failed: input was 5
  left: 7
 right: 10
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace


failures:
    doubles

test result: FAILED. 0 passed; 1 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

`assert_eq!` prints both sides, and extra arguments add an explanation.

## Panics, Result and ignoring

```rust
fn divide(a: i32, b: i32) -> i32 {
    a / b
}

#[test]
#[should_panic(expected = "divide by zero")]
fn rejects_zero() {
    divide(1, std::hint::black_box(0));
}

#[test]
fn can_return_result() -> Result<(), std::num::ParseIntError> {
    let n: i32 = "42".parse()?;
    assert!(matches!(n, 40..=49));
    Ok(())
}

#[test]
#[ignore = "needs a database"]
fn slow_integration() {
    unreachable!();
}
```

```text

running 3 tests
test can_return_result ... ok
test rejects_zero - should panic ... ok
test slow_integration ... ignored, needs a database

test result: ok. 2 passed; 0 failed; 1 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Always give `should_panic` an `expected`: otherwise any panic passes the test. Ignored tests run with `cargo test -- --ignored`.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)
- [Unit testing in .NET](../../../csharp/modules/16-testing-unit/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [The Book: testing](https://doc.rust-lang.org/book/ch11-00-testing.html)
- [cargo test](https://doc.rust-lang.org/cargo/commands/cargo-test.html)
- [rustc: tests](https://doc.rust-lang.org/rustc/tests/index.html)
- [rustdoc: documentation tests](https://doc.rust-lang.org/rustdoc/write-documentation/documentation-tests.html)
- [Clippy](https://doc.rust-lang.org/clippy/)
