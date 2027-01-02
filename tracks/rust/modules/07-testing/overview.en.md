---
title: "07 · Testing"
lang: en
track: rust
kind: module
doc: overview
slug: 07-testing
part: 1
levels: [1, 2, 3, 4]
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 07 · Testing

🌐 [Русский](overview.ru.md) · **English**

> Testing is built in: a function marked `#[test]` is a test, and `cargo test` runs unit, integration and documentation tests. Some bugs other languages catch with tests do not compile here.

## In short

Test runs, failure messages and `clippy` findings were produced with Cargo 1.100.1.

## Key ideas

- Unit tests live next to the code and see private items.
- Integration tests in `tests/` see only the public API.
- Documentation examples run too.
- Fakes are built on traits.
- `clippy` and `rustfmt` are part of the checks.

## Minimal example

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

## When to use and when not

| What to check | Where |
|---|---|
| Internal logic | `mod tests` in the same file |
| The public API as a whole | `tests/*.rs` |
| An example for users | a doc test |
| Performance | a benchmark (`criterion`) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | unit tests, assert, should_panic |
| [2. Advanced theory](advanced.en.md) | integration and doc tests, fakes, clippy |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 07-testing level 5` |
| 6. Tests | not created yet — `/learn rust 07-testing level 6` |

## Related materials

- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)
- [Unit testing in .NET](../../../csharp/modules/16-testing-unit/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [09 · Testing asynchronous code (Rust async)](../../../rust-async/modules/09-testing-async/overview.en.md)
- [08 · Testing tools (Rust CLI)](../../../rust-cli/modules/08-testing/overview.en.md)
- [10 · Testing and debugging (Rust Wasm)](../../../rust-wasm/modules/10-testing-and-debugging/overview.en.md)
- [11 · Testing and firmware updates (Rust embedded)](../../../rust-embedded/modules/11-testing-and-updates/overview.en.md)
