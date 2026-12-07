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
updated: 2026-12-07
---

# Quiz: 05 · Error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `?` in a function returning `()`:

- A) Works
- B) A compile error
- C) Panics on error
- D) Ignores the error

<details><summary>Answer</summary>

**B.** There is nowhere to return the error.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `Err("x").unwrap_or(5)`:

- A) A panic
- B) `Err`
- C) 5
- D) `x`

<details><summary>Answer</summary>

**C.** The fallback value.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 An unused `Result`:

- A) Panics on error
- B) Always a compile error
- C) Nothing
- D) A compiler warning

<details><summary>Answer</summary>

**D.** The type is `#[must_use]`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `?` converts the error type through:

- A) `From`
- B) `Display`
- C) `Debug`
- D) `Clone`

<details><summary>Answer</summary>

**A.** It calls `From::from`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `{:#}` on an `anyhow::Error`:

- A) JSON
- B) The whole cause chain
- C) Only the context
- D) The backtrace

<details><summary>Answer</summary>

**B.** Causes joined with colons.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 For a library whose callers distinguish errors:

- A) `anyhow::Error`
- B) `panic!`
- C) Your own `enum`
- D) `String`

<details><summary>Answer</summary>

**C.** Variants can be matched.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `["1","x","y"]` into `Result<Vec<i32>,_>`:

- A) All errors
- B) `Ok([1])`
- C) A panic
- D) The first error

<details><summary>Answer</summary>

**D.** Iteration stops there.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 With `panic = "abort"`, destructors on panic:

- A) Do not run
- B) Run
- C) Run only for `Box`
- D) Run on another thread

<details><summary>Answer</summary>

**A.** The process ends at once.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A panic in a spawned thread:

- A) Moves to the main thread
- B) `join` returns `Err`
- C) Always ends the process
- D) Vanishes without trace

<details><summary>Answer</summary>

**B.** That thread dies, others live.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A huge struct inside an error variant:

- A) Is forbidden
- B) Goes to the heap automatically
- C) Enlarges every `Result`
- D) Has no effect on success

<details><summary>Answer</summary>

**C.** An `enum` is sized by its largest variant.
→ [Expert theory](expert.en.md)

</details>
