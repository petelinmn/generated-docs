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
updated: 2026-12-08
---

# Quiz: 07 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What makes a function a test?

- A) Returning `bool`
- B) The `#[test]` attribute
- C) A `test_` prefix
- D) Living in `tests.rs`

<details><summary>Answer</summary>

**B.** The name does not matter.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A private function is tested:

- A) It cannot be
- B) In a doc test
- C) In a module in the same file
- D) In `tests/`

<details><summary>Answer</summary>

**C.** A child module sees private items.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `assert!(false)` in a test:

- A) Returns `Err`
- B) A warning
- C) The test is skipped
- D) A panic, the test fails

<details><summary>Answer</summary>

**D.** Assertions panic.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Where do integration tests live?

- A) `tests/`
- B) `src/tests/`
- C) `test/`
- D) `benches/`

<details><summary>Answer</summary>

**A.** Each file is its own crate.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `cargo test private` runs:

- A) Nothing
- B) Tests with `private` in the name
- C) Only private functions
- D) The file `private.rs`

<details><summary>Answer</summary>

**B.** It is a substring filter.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A code block in `///` on a library function:

- A) Is checked by `clippy`
- B) Is ignored
- C) Is compiled and run by tests
- D) Is only displayed

<details><summary>Answer</summary>

**C.** It is a doc test.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `cargo fmt --check` printed nothing:

- A) The command is broken
- B) There are no files
- C) `--write` is needed
- D) The code is formatted

<details><summary>Answer</summary>

**D.** Differences would be shown.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Two tests write the same file and sometimes fail:

- A) They run in parallel
- B) A compiler bug
- C) `assert` is nondeterministic
- D) `#[ignore]` is always needed

<details><summary>Answer</summary>

**A.** Give each its own path.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The `--test-threads=1` argument goes:

- A) Instead of `test`
- B) After `--`
- C) Before `test`
- D) In `Cargo.toml`

<details><summary>Answer</summary>

**B.** It is for the test binary.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 To check `unsafe` code for UB:

- A) `cargo tree`
- B) `cargo doc`
- C) Miri
- D) `rustfmt`

<details><summary>Answer</summary>

**C.** It is a checking interpreter.
→ [Expert theory](expert.en.md)

</details>
