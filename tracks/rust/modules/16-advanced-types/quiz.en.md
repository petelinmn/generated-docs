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
updated: 2026-12-07
---

# Quiz: 16 · Advanced type system

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many implementations of a trait with an associated type can one type have?

- A) None
- B) One
- C) One per `Item`
- D) Unlimited

<details><summary>Answer</summary>

**B.** Several need a trait parameter.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `type UserId = u64; type OrderId = u64;` with swapped arguments:

- A) A warning
- B) A panic
- C) Compile
- D) A type error

<details><summary>Answer</summary>

**C.** An alias creates no type.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `fn dup(&self) -> Self` in a trait used as `dyn`:

- A) Is allowed
- B) Panics
- C) Allocates a `Box`
- D) Makes it incompatible

<details><summary>Answer</summary>

**D.** The size of `Self` is unknown.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Calling `send` on `Connection<Closed>` in typestate:

- A) A compile error
- B) A panic
- C) `Err`
- D) Does nothing

<details><summary>Answer</summary>

**A.** That type has no such method.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `size_of::<&str>()` on a 64-bit target:

- A) 24
- B) 16
- C) 8
- D) 1

<details><summary>Answer</summary>

**B.** Address and length.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 With `impl<T: Debug> Tr for T`, adding `impl Tr for u32`:

- A) The blanket one wins
- B) Chosen at run time
- C) Conflicting implementations
- D) The specific one wins

<details><summary>Answer</summary>

**C.** There is no stable specialization.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Why can `Iterator` not hand out `&mut` into its own buffer?

- A) `next` takes `self`
- B) `unsafe` is always needed
- C) It can
- D) `Item` does not depend on the `next` borrow

<details><summary>Answer</summary>

**D.** GATs solve it.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Which expression has type `!`?

- A) `panic!()`
- B) `()`
- C) `None`
- D) `Ok(())`

<details><summary>Answer</summary>

**A.** Control never returns.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A `Box<dyn Trait>` struct field with no lifetime means:

- A) An error
- B) `+ 'static`
- C) `+ '_`
- D) Any lifetime

<details><summary>Answer</summary>

**B.** The default object lifetime.
→ [Expert theory](expert.en.md)

</details>
