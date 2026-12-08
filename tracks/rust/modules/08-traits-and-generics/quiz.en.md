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
updated: 2026-12-08
---

# Quiz: 08 · Traits and generics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fn f<T>(a: T, b: T) -> bool { a == b }`:

- A) Compares addresses
- B) Needs `T: PartialEq` to compile
- C) Always compiles
- D) Fails at the call

<details><summary>Answer</summary>

**B.** The operation needs a trait.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A method with a body in a trait:

- A) Requires `dyn`
- B) Is invalid
- C) Can be overridden
- D) Cannot be overridden

<details><summary>Answer</summary>

**C.** It is a default.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `derive(Ord)` on a struct compares:

- A) Fields alphabetically
- B) Addresses
- C) Only the first field
- D) Fields in declaration order

<details><summary>Answer</summary>

**D.** Lexicographically.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Different types in one `Vec`:

- A) `Vec<Box<dyn Trait>>`
- B) `Vec<impl Trait>`
- C) `Vec<T>` with `T: Trait`
- D) `Vec<Trait>`

<details><summary>Answer</summary>

**A.** `T` is always a single type.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `impl<T: Display> Shout for T` gives `shout` to:

- A) Nobody
- B) Every `Display` type
- C) Only your own types
- D) Only `String`

<details><summary>Answer</summary>

**B.** It is a blanket implementation.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 With `Display` implemented, `to_string`:

- A) Requires `derive`
- B) Uses `Debug`
- C) Is available automatically
- D) Must be written

<details><summary>Answer</summary>

**C.** Via a blanket implementation.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Can `-> impl Iterator` return different iterator types in different branches?

- A) Yes
- B) Only in release
- C) Only for `Vec`
- D) No

<details><summary>Answer</summary>

**D.** One type only; otherwise `Box<dyn …>`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `impl Display for Vec<u8>` in your crate:

- A) Forbidden
- B) Allowed
- C) Allowed in tests
- D) Overrides the standard one

<details><summary>Answer</summary>

**A.** Both are foreign.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Monomorphization gives:

- A) Run-time type checks
- B) Direct calls at the cost of code size
- C) A smaller binary
- D) Vtable calls

<details><summary>Answer</summary>

**B.** A copy per type.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `f64` implements:

- A) `Eq`
- B) `Hash`
- C) `PartialOrd` but not `Ord`
- D) `Ord`

<details><summary>Answer</summary>

**C.** Because of `NaN`.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A generic method in a trait used as `dyn`:

- A) Works normally
- B) Is monomorphized at run time
- C) Is ignored
- D) Makes the trait not dyn-compatible

<details><summary>Answer</summary>

**D.** No vtable can be built.
→ [Expert theory](expert.en.md)

</details>
