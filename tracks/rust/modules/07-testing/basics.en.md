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
updated: 2026-12-24
---

# 07 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Code verified only by running it by hand breaks unnoticed. In [module 05](../05-error-handling/basics.en.md) functions returned `Result` and in [module 06](../06-modules-and-crates/basics.en.md) code was laid out in modules: tests rely on both. The module shows built-in Rust testing: `#[test]`, `assert!`, `cargo test`. By the end of the module the reader can:

- write unit tests in a `#[cfg(test)]` module;
- read the failure report of `assert_eq!`;
- check panics (`should_panic`), return `Result` and skip tests (`ignore`);
- tell unit tests, integration tests and documentation tests apart.

## The model: control examples next to the code

A **test** is a function with the attribute `#[test]` that calls the code under test and compares the result with the expectation; it passes if it does not panic. An analogy: a control example written next to a formula. `assert!` and `assert_eq!` cause a panic with a clear message (both sides of the comparison). Three places for tests: **unit** tests lie in the file itself in a `#[cfg(test)]` module (they do not enter a normal build) and see private items; **integration** tests lie in the `tests/` folder and see only the public interface like an external user; **documentation tests** are code examples in `///` comments that are also run.

```mermaid
flowchart LR
  C["cargo test"] --> U["unit: #[cfg(test)] mod tests in src/"]
  C --> I["integration: tests/*.rs (public API only)"]
  C --> DT["doc-tests: examples in ///"]
  U & I & DT --> R["report: ok / FAILED / ignored"]
```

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

## A scenario: three kinds of tests in one package

`cargo test` runs three kinds of tests at once: unit tests (inside `src`), integration tests (the `tests/` folder) and documentation tests (examples in `///`). A package `learn` with the function `slug`:

`src/lib.rs`:

```rust
/// Turns a title into a URL slug.
///
/// ```
/// assert_eq!(learn::slug("Hello Rust"), "hello-rust");
/// ```
pub fn slug(title: &str) -> String {
    title.to_lowercase().split_whitespace().collect::<Vec<_>>().join("-")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn empty_title_gives_empty_slug() {
        assert!(slug("   ").is_empty());
    }
}
```

`tests/public_api.rs`:

```rust
// An integration test: a separate crate that sees only the public API.
use learn::slug;

#[test]
fn collapses_whitespace() {
    assert_eq!(slug("  many   spaces here "), "many-spaces-here");
}
```

```text
     Running unittests src/lib.rs
running 1 test
test tests::empty_title_gives_empty_slug ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out

     Running tests/public_api.rs
running 1 test
test collapses_whitespace ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out

   Doc-tests learn
running 1 test
test src/lib.rs - slug (line 3) ... ok
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out
```

### Walkthrough

- A unit test lies next to the code in the module `#[cfg(test)]` and sees private functions through `use super::*`.
- An integration test from `tests/` is a separate crate: it connects the package as an external one (`use learn::slug`) and sees only the public interface so it checks what clients use.
- An example in a `///` comment inside a code block is compiled and run as a test: documentation does not go stale while `cargo test` passes.
- Running by name: `cargo test collapses` selects tests whose name contains this string and the others are marked as filtered out.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| check an internal function | a unit test next to the code | an integration test |
| check the public interface as a client sees it | `tests/*.rs` | a unit test with `use super::*` |
| a usage example that does not go stale | a documentation test (`///`) | an example in the README |
| check that a function panics | `#[should_panic(expected = ...)]` | `should_panic` without `expected` |
| a long test (a database, a network) | `#[ignore = "reason"]` | always running it |
| a test that uses `?` | a test returning `Result` | `unwrap` on every line |

Comparison with analogues: The built-in framework is simpler than xUnit in [C#](../../../csharp/modules/16-testing-unit/overview.en.md): no packages and no runner are needed and documentation tests have no analogue. Compared with [Go](../../../golang/modules/07-testing/basics.en.md) tests lie in the same file and not in `*_test.go`. General principles are in [designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why must `expected` be given for `#[should_panic]`?
2. Where should a test of a private function lie and where a test of the public interface?
3. What does `cargo test -- --ignored` do?

<details>
<summary>Answers</summary>

1. Without `expected` the test passes on any panic including one caused by another error; `expected = "divide by zero"` checks the text of the message.
2. A private function is tested in a unit test inside the file (`#[cfg(test)]`, `use super::*`) and the public interface in `tests/*.rs` where only `pub` is visible.
3. It runs only tests marked `#[ignore]` (for example long ones or ones that need a database); a plain `cargo test` skips them.

</details>

## Summary

- A test is a function with `#[test]`; it passes if it does not panic; `cargo test` runs all kinds of tests.
- Unit tests lie in `#[cfg(test)] mod tests` and see private items; integration tests lie in `tests/` and see only public ones.
- Examples in `///` run as documentation tests.
- `assert_eq!` shows both sides of the comparison and accepts an explanation; `should_panic` always with `expected`.
- A test may return `Result` (to use `?`) and be marked `#[ignore = "reason"]`; run by name with `cargo test part_of_name`.

**Next:** how to write code that works with different types — traits and generics — in [module 08](../08-traits-and-generics/basics.en.md).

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
