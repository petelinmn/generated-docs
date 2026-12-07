---
title: "Quiz: 07 · Testing"
lang: en
track: rust
kind: module
doc: quiz
slug: 07-testing
part: 1
tags: [rust, testing, cargo-test, doctest, clippy]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 07 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A private function is tested:

- A) In a doc test
- B) In a module in the same file
- C) In `tests/`
- D) It cannot be

<details><summary>Answer</summary>

**B.** A child module sees private items.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `assert!(false)` in a test:

- A) A warning
- B) The test is skipped
- C) A panic, the test fails
- D) Returns `Err`

<details><summary>Answer</summary>

**C.** Assertions panic.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Where do integration tests live?

- A) `src/tests/`
- B) `test/`
- C) `benches/`
- D) `tests/`

<details><summary>Answer</summary>

**D.** Each file is its own crate.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `cargo test private` runs:

- A) Tests with `private` in the name
- B) Only private functions
- C) The file `private.rs`
- D) Nothing

<details><summary>Answer</summary>

**A.** It is a substring filter.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A code block in `///` on a library function:

- A) Is ignored
- B) Is compiled and run by tests
- C) Is only displayed
- D) Is checked by `clippy`

<details><summary>Answer</summary>

**B.** It is a doc test.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `cargo fmt --check` printed nothing:

- A) There are no files
- B) `--write` is needed
- C) The code is formatted
- D) The command is broken

<details><summary>Answer</summary>

**C.** Differences would be shown.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Two tests write the same file and sometimes fail:

- A) A compiler bug
- B) `assert` is nondeterministic
- C) `#[ignore]` is always needed
- D) They run in parallel

<details><summary>Answer</summary>

**D.** Give each its own path.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 The `--test-threads=1` argument goes:

- A) After `--`
- B) Before `test`
- C) In `Cargo.toml`
- D) Instead of `test`

<details><summary>Answer</summary>

**A.** It is for the test binary.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 To check `unsafe` code for UB:

- A) `cargo doc`
- B) Miri
- C) `rustfmt`
- D) `cargo tree`

<details><summary>Answer</summary>

**B.** It is a checking interpreter.
→ [Expert theory](expert.en.md)

</details>
