---
title: "Quiz: 16 · Advanced type system"
lang: en
track: rust
kind: module
doc: quiz
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 16 · Advanced type system

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A vector of different types sharing a trait:

- A) `Vec<Trait>`
- B) `Vec<Box<dyn Trait>>`
- C) `Vec<impl Trait>`
- D) `Vec<T>`

<details><summary>Answer</summary>

**B.** An object behind a pointer.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How many implementations of a trait with an associated type can one type have?

- A) Unlimited
- B) None
- C) One
- D) One per `Item`

<details><summary>Answer</summary>

**C.** Several need a trait parameter.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `type UserId = u64; type OrderId = u64;` with swapped arguments:

- A) A type error
- B) A warning
- C) A panic
- D) Compile

<details><summary>Answer</summary>

**D.** An alias creates no type.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `fn dup(&self) -> Self` in a trait used as `dyn`:

- A) Makes it incompatible
- B) Is allowed
- C) Panics
- D) Allocates a `Box`

<details><summary>Answer</summary>

**A.** The size of `Self` is unknown.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Calling `send` on `Connection<Closed>` in typestate:

- A) Does nothing
- B) A compile error
- C) A panic
- D) `Err`

<details><summary>Answer</summary>

**B.** That type has no such method.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `size_of::<&str>()` on a 64-bit target:

- A) 1
- B) 24
- C) 16
- D) 8

<details><summary>Answer</summary>

**C.** Address and length.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 With `impl<T: Debug> Tr for T`, adding `impl Tr for u32`:

- A) The specific one wins
- B) The blanket one wins
- C) Chosen at run time
- D) Conflicting implementations

<details><summary>Answer</summary>

**D.** There is no stable specialization.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why can `Iterator` not hand out `&mut` into its own buffer?

- A) `Item` does not depend on the `next` borrow
- B) `next` takes `self`
- C) `unsafe` is always needed
- D) It can

<details><summary>Answer</summary>

**A.** GATs solve it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which expression has type `!`?

- A) `Ok(())`
- B) `panic!()`
- C) `()`
- D) `None`

<details><summary>Answer</summary>

**B.** Control never returns.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A `Box<dyn Trait>` struct field with no lifetime means:

- A) Any lifetime
- B) An error
- C) `+ 'static`
- D) `+ '_`

<details><summary>Answer</summary>

**C.** The default object lifetime.
→ [Expert theory](expert.en.md)

</details>
