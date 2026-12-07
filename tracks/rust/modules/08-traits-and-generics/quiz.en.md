---
title: "Quiz: 08 · Traits and generics"
lang: en
track: rust
kind: module
doc: quiz
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 08 · Traits and generics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A method with a body in a trait:

- A) Is invalid
- B) Can be overridden
- C) Cannot be overridden
- D) Requires `dyn`

<details><summary>Answer</summary>

**B.** It is a default.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `derive(Ord)` on a struct compares:

- A) Addresses
- B) Only the first field
- C) Fields in declaration order
- D) Fields alphabetically

<details><summary>Answer</summary>

**C.** Lexicographically.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Different types in one `Vec`:

- A) `Vec<impl Trait>`
- B) `Vec<T>` with `T: Trait`
- C) `Vec<Trait>`
- D) `Vec<Box<dyn Trait>>`

<details><summary>Answer</summary>

**D.** `T` is always a single type.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `impl<T: Display> Shout for T` gives `shout` to:

- A) Every `Display` type
- B) Only your own types
- C) Only `String`
- D) Nobody

<details><summary>Answer</summary>

**A.** It is a blanket implementation.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 With `Display` implemented, `to_string`:

- A) Uses `Debug`
- B) Is available automatically
- C) Must be written
- D) Requires `derive`

<details><summary>Answer</summary>

**B.** Via a blanket implementation.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Can `-> impl Iterator` return different iterator types in different branches?

- A) Only in release
- B) Only for `Vec`
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** One type only; otherwise `Box<dyn …>`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `impl Display for Vec<u8>` in your crate:

- A) Allowed
- B) Allowed in tests
- C) Overrides the standard one
- D) Forbidden

<details><summary>Answer</summary>

**D.** Both are foreign.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Monomorphization gives:

- A) Direct calls at the cost of code size
- B) A smaller binary
- C) Vtable calls
- D) Run-time type checks

<details><summary>Answer</summary>

**A.** A copy per type.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `f64` implements:

- A) `Hash`
- B) `PartialOrd` but not `Ord`
- C) `Ord`
- D) `Eq`

<details><summary>Answer</summary>

**B.** Because of `NaN`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A generic method in a trait used as `dyn`:

- A) Is monomorphized at run time
- B) Is ignored
- C) Makes the trait not dyn-compatible
- D) Works normally

<details><summary>Answer</summary>

**C.** No vtable can be built.
→ [Expert theory](expert.en.md)

</details>
