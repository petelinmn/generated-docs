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
updated: 2026-12-07
---

# Quiz: 03 · Structs, enums and patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Some(5) + 1`:

- A) A panic
- B) A compile error
- C) `Some(6)`
- D) 6

<details><summary>Answer</summary>

**B.** An `Option` is not a number.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A variant is added to an `enum` matched without `_`:

- A) The variant is ignored
- B) A warning
- C) A compile error
- D) A run-time panic

<details><summary>Answer</summary>

**C.** The compiler lists every such place.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 In `let Some(x) = value else { … };` the `else` block:

- A) Provides a value for `x`
- B) Is optional
- C) Always runs
- D) Must diverge

<details><summary>Answer</summary>

**D.** `return`, `break`, `panic!`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `None::<i32>.unwrap_or_default()`:

- A) 0
- B) A panic
- C) `None`
- D) -1

<details><summary>Answer</summary>

**A.** The `i32` default.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Does `[first, .., last]` match `[1]`:

- A) A panic
- B) No, at least two are needed
- C) Yes, `first == last`
- D) Yes, `last` is empty

<details><summary>Answer</summary>

**B.** They are two separate elements.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 In `if let Some(s) = &user.name`, `name`:

- A) Is copied
- B) Is cleared
- C) Stays in place
- D) Is moved

<details><summary>Answer</summary>

**C.** `s` is a reference.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `Some(4).filter(\|n\| *n > 10)`:

- A) `Some(4)`
- B) `false`
- C) A panic
- D) `None`

<details><summary>Answer</summary>

**D.** The predicate fails.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `size_of::<Option<&u8>>()` on a 64-bit machine:

- A) 8
- B) 9
- C) 16
- D) 4

<details><summary>Answer</summary>

**A.** No tag is needed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A guarded arm in exhaustiveness checking:

- A) Always makes `match` non-exhaustive
- B) Does not count
- C) Counts fully
- D) Forbids `_`

<details><summary>Answer</summary>

**B.** The condition may be false.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `#[non_exhaustive]` on a public `enum`:

- A) Hides the variants
- B) Applies only inside the crate
- C) Other crates must have a `_` arm
- D) Forbids `match`

<details><summary>Answer</summary>

**C.** New variants stop being breaking.
→ [Expert theory](expert.en.md)

</details>
