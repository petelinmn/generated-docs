---
title: "Quiz: 03 · Structs, enums and patterns"
lang: en
track: rust
kind: module
doc: quiz
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 03 · Structs, enums and patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A method that modifies a struct takes:

- A) Nothing
- B) `&mut self`
- C) `&self`
- D) `self: &str`

<details><summary>Answer</summary>

**B.** It needs an exclusive reference.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `Some(5) + 1`:

- A) 6
- B) A panic
- C) A compile error
- D) `Some(6)`

<details><summary>Answer</summary>

**C.** An `Option` is not a number.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A variant is added to an `enum` matched without `_`:

- A) A run-time panic
- B) The variant is ignored
- C) A warning
- D) A compile error

<details><summary>Answer</summary>

**D.** The compiler lists every such place.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 In `let Some(x) = value else { … };` the `else` block:

- A) Must diverge
- B) Provides a value for `x`
- C) Is optional
- D) Always runs

<details><summary>Answer</summary>

**A.** `return`, `break`, `panic!`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `None::<i32>.unwrap_or_default()`:

- A) -1
- B) 0
- C) A panic
- D) `None`

<details><summary>Answer</summary>

**B.** The `i32` default.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does `[first, .., last]` match `[1]`:

- A) Yes, `last` is empty
- B) A panic
- C) No, at least two are needed
- D) Yes, `first == last`

<details><summary>Answer</summary>

**C.** They are two separate elements.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 In `if let Some(s) = &user.name`, `name`:

- A) Is moved
- B) Is copied
- C) Is cleared
- D) Stays in place

<details><summary>Answer</summary>

**D.** `s` is a reference.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `Some(4).filter(|n| *n > 10)`:

- A) `None`
- B) `Some(4)`
- C) `false`
- D) A panic

<details><summary>Answer</summary>

**A.** The predicate fails.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `size_of::<Option<&u8>>()` on a 64-bit machine:

- A) 4
- B) 8
- C) 9
- D) 16

<details><summary>Answer</summary>

**B.** No tag is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A guarded arm in exhaustiveness checking:

- A) Forbids `_`
- B) Always makes `match` non-exhaustive
- C) Does not count
- D) Counts fully

<details><summary>Answer</summary>

**C.** The condition may be false.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `#[non_exhaustive]` on a public `enum`:

- A) Forbids `match`
- B) Hides the variants
- C) Applies only inside the crate
- D) Other crates must have a `_` arm

<details><summary>Answer</summary>

**D.** New variants stop being breaking.
→ [Expert theory](expert.en.md)

</details>
