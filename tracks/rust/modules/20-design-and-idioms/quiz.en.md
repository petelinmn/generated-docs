---
title: "Quiz: 20 · Design and idioms"
lang: en
track: rust
kind: module
doc: quiz
slug: 20-design-and-idioms
part: 3
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 20 · Design and idioms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The best parameter type for reading a list of numbers:

- A) `&mut Vec<u32>`
- B) `&[u32]`
- C) `&Vec<u32>`
- D) `Vec<u32>`

<details><summary>Answer</summary>

**B.** Accepts any slice.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 For a conversion that may fail:

- A) `Into`
- B) `AsRef`
- C) `TryFrom`
- D) `From`

<details><summary>Answer</summary>

**C.** `From` must not fail.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The field is private. Writing `Percent(200)` outside the module:

- A) Panics
- B) Returns `None`
- C) Works
- D) Does not compile

<details><summary>Answer</summary>

**D.** The tuple constructor is private.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A variant is added to a public `enum` without `non_exhaustive`:

- A) It is a major change
- B) A minor change
- C) A patch change
- D) Invisible to users

<details><summary>Answer</summary>

**A.** Exhaustive matches break.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `non_exhaustive` affects `match`:

- A) Nowhere
- B) Only in other crates
- C) Everywhere
- D) Only in tests

<details><summary>Answer</summary>

**B.** Inside the crate all variants are known.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `let _ = Guard::new();`:

- A) It is never created
- B) It leaks
- C) The guard is dropped at once
- D) It lives to the end of the block

<details><summary>Answer</summary>

**C.** Name it `_guard`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Crate versions `0.2.0` and `0.3.0` for Cargo are:

- A) Compatible
- B) The same
- C) The higher one always wins
- D) Incompatible

<details><summary>Answer</summary>

**D.** The leftmost non-zero part differs.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Adding a defaulted trait item is:

- A) Possibly breaking
- B) Always safe
- C) Always major
- D) Impossible

<details><summary>Answer</summary>

**A.** A name may become ambiguous.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A third-party type in your public signature:

- A) Is copied into your crate
- B) Ties your compatibility to its major
- C) Changes nothing
- D) Is forbidden

<details><summary>Answer</summary>

**B.** It is part of your API.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `store.record()` rejected inside a loop over `store.items()`?

- A) `record` consumes `store`
- B) It is a thread race
- C) `items()` borrows the whole struct
- D) A `Vec` cannot be read

<details><summary>Answer</summary>

**C.** A `&self` signature says nothing about fields.
→ [Expert theory](expert.en.md)

</details>
