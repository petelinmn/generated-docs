---
title: "Quiz: 05 · Error handling"
lang: en
track: rust
kind: module
doc: quiz
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-08
---

# Quiz: 05 · Error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `"x".parse::<i32>()` returns:

- A) `None`
- B) `Err`
- C) 0
- D) A panic

<details><summary>Answer</summary>

**B.** Parsing yields a `Result`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `?` in a function returning `()`:

- A) Ignores the error
- B) Works
- C) A compile error
- D) Panics on error

<details><summary>Answer</summary>

**C.** There is nowhere to return the error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `Err("x").unwrap_or(5)`:

- A) `x`
- B) A panic
- C) `Err`
- D) 5

<details><summary>Answer</summary>

**D.** The fallback value.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 An unused `Result`:

- A) A compiler warning
- B) Panics on error
- C) Always a compile error
- D) Nothing

<details><summary>Answer</summary>

**A.** The type is `#[must_use]`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `?` converts the error type through:

- A) `Clone`
- B) `From`
- C) `Display`
- D) `Debug`

<details><summary>Answer</summary>

**B.** It calls `From::from`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `{:#}` on an `anyhow::Error`:

- A) The backtrace
- B) JSON
- C) The whole cause chain
- D) Only the context

<details><summary>Answer</summary>

**C.** Causes joined with colons.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 For a library whose callers distinguish errors:

- A) `String`
- B) `anyhow::Error`
- C) `panic!`
- D) Your own `enum`

<details><summary>Answer</summary>

**D.** Variants can be matched.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `["1","x","y"]` into `Result<Vec<i32>,_>`:

- A) The first error
- B) All errors
- C) `Ok([1])`
- D) A panic

<details><summary>Answer</summary>

**A.** Iteration stops there.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 With `panic = "abort"`, destructors on panic:

- A) Run on another thread
- B) Do not run
- C) Run
- D) Run only for `Box`

<details><summary>Answer</summary>

**B.** The process ends at once.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A panic in a spawned thread:

- A) Vanishes without trace
- B) Moves to the main thread
- C) `join` returns `Err`
- D) Always ends the process

<details><summary>Answer</summary>

**C.** That thread dies, others live.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A huge struct inside an error variant:

- A) Has no effect on success
- B) Is forbidden
- C) Goes to the heap automatically
- D) Enlarges every `Result`

<details><summary>Answer</summary>

**D.** An `enum` is sized by its largest variant.
→ [Expert theory](expert.en.md)

</details>
