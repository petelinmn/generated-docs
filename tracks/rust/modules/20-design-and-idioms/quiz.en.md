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
updated: 2026-12-07
---

# Quiz: 20 · Design and idioms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 For a conversion that may fail:

- A) `AsRef`
- B) `TryFrom`
- C) `From`
- D) `Into`

<details><summary>Answer</summary>

**B.** `From` must not fail.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The field is private. Writing `Percent(200)` outside the module:

- A) Returns `None`
- B) Works
- C) Does not compile
- D) Panics

<details><summary>Answer</summary>

**C.** The tuple constructor is private.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A variant is added to a public `enum` without `non_exhaustive`:

- A) A minor change
- B) A patch change
- C) Invisible to users
- D) It is a major change

<details><summary>Answer</summary>

**D.** Exhaustive matches break.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `non_exhaustive` affects `match`:

- A) Only in other crates
- B) Everywhere
- C) Only in tests
- D) Nowhere

<details><summary>Answer</summary>

**A.** Inside the crate all variants are known.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `let _ = Guard::new();`:

- A) It leaks
- B) The guard is dropped at once
- C) It lives to the end of the block
- D) It is never created

<details><summary>Answer</summary>

**B.** Name it `_guard`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Crate versions `0.2.0` and `0.3.0` for Cargo are:

- A) The same
- B) The higher one always wins
- C) Incompatible
- D) Compatible

<details><summary>Answer</summary>

**C.** The leftmost non-zero part differs.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Adding a defaulted trait item is:

- A) Always safe
- B) Always major
- C) Impossible
- D) Possibly breaking

<details><summary>Answer</summary>

**D.** A name may become ambiguous.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 A third-party type in your public signature:

- A) Ties your compatibility to its major
- B) Changes nothing
- C) Is forbidden
- D) Is copied into your crate

<details><summary>Answer</summary>

**A.** It is part of your API.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why is `store.record()` rejected inside a loop over `store.items()`?

- A) It is a thread race
- B) `items()` borrows the whole struct
- C) A `Vec` cannot be read
- D) `record` consumes `store`

<details><summary>Answer</summary>

**B.** A `&self` signature says nothing about fields.
→ [Expert theory](expert.en.md)

</details>
