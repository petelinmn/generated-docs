---
title: "07 · Testing: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 07 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). How the test runner works, and techniques.

## Parallelism and output

- Tests run in parallel on threads of one process: shared files, environment variables and global state cause flakiness.
- `cargo test -- --test-threads=1` runs them one at a time.
- Output of passing tests is hidden; `-- --nocapture` shows it.
- Arguments before `--` go to Cargo, after it to the test binary.
- `--exact` turns off substring matching.
- Changing environment variables (`std::env::set_var`) is `unsafe` in edition 2024 precisely because of threads.

> ⚠️ Check: The `--ignored`, `--nocapture` and `--exact` flags and `set_var` were not run here.

## Doc tests

| Block label | Behaviour |
|---|---|
| none | compiled and run |
| `no_run` | compiled only |
| `compile_fail` | must fail to compile |
| `ignore` | skipped |
| `should_panic` | must panic |

Lines starting with `#` run but are hidden in the rendered documentation. Doc tests work only for library crates.

> ⚠️ Check: Only an unlabelled block was run here.

## Further tools

| Tool | Purpose |
|---|---|
| `proptest`, `quickcheck` | properties on random data |
| `criterion` | statistical benchmarks |
| `mockall` | generated mocks |
| `insta` | output snapshots |
| `cargo nextest` | a faster runner |
| `cargo llvm-cov` | coverage |
| Miri | finds undefined behaviour in `unsafe` |
| `cargo fuzz` | fuzzing (needs nightly) |

Each integration test file is a separate crate, so many files slow linking; put shared helpers in `tests/common/mod.rs`.

> ⚠️ Check: The tools in the table were not run here.

## Interview questions

<details><summary>1. Why `#[cfg(test)]`?</summary>

To keep tests out of normal builds.

→ [basics](basics.en.md#unit-tests)

</details>

<details><summary>2. What does `assert_eq!` print?</summary>

The left and right values.

→ [basics](basics.en.md#a-failing-test)

</details>

<details><summary>3. Why `expected` on `should_panic`?</summary>

So an unrelated panic does not pass.

→ [basics](basics.en.md#panics-result-and-ignoring)

</details>

<details><summary>4. What can an integration test see?</summary>

Only the public API.

→ [advanced](advanced.en.md#three-kinds-of-test)

</details>

<details><summary>5. How to fake a dependency?</summary>

Implement its trait in the test.

→ [advanced](advanced.en.md#fakes-through-traits)

</details>

<details><summary>6. What does `-D warnings` do?</summary>

Turns warnings into errors.

→ [advanced](advanced.en.md#clippy-and-rustfmt)

</details>

<details><summary>7. Do tests run in parallel?</summary>

Yes, on threads.

→ [expert](expert.en.md#parallelism-and-output)

</details>

<details><summary>8. How to see a passing test's output?</summary>

`-- --nocapture`.

→ [expert](expert.en.md#parallelism-and-output)

</details>

<details><summary>9. What is `compile_fail`?</summary>

The example must not compile.

→ [expert](expert.en.md#doc-tests)

</details>

<details><summary>10. What finds undefined behaviour?</summary>

Miri.

→ [expert](expert.en.md#further-tools)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
