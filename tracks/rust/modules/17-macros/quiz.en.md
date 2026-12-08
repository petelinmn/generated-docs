---
title: "Quiz: 17 · Macros"
lang: en
track: rust
kind: module
doc: quiz
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-08
---

# Quiz: 17 · Macros

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a macro call look different?

- A) It does not
- B) An exclamation mark
- C) An `@` prefix
- D) Square brackets are required

<details><summary>Answer</summary>

**B.** `name!(…)`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `$($x:expr),+` on empty input:

- A) Panics
- B) Substitutes `()`
- C) Does not match
- D) Gives an empty list

<details><summary>Answer</summary>

**C.** `+` needs at least one.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A `($x:literal)` arm called with a variable:

- A) Substitutes the value
- B) A panic
- C) Evaluates at build time
- D) A compile error

<details><summary>Answer</summary>

**D.** A variable is not a literal.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `square!(1 + 2)` with body `$x * $x`:

- A) 9
- B) 5
- C) 7
- D) An error

<details><summary>Answer</summary>

**A.** The `expr` fragment stays grouped.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `let` whose name comes from the macro body:

- A) Is a declaration error
- B) Is invisible to the caller
- C) Is visible
- D) Replaces the caller's variable

<details><summary>Answer</summary>

**B.** Hygiene.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A macro defined below its use in the same file:

- A) A warning
- B) A panic
- C) Is not found
- D) Works, like a function

<details><summary>Answer</summary>

**C.** Textual scoping.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The argument `next()` in `if $a > $b { $a }`:

- A) Is always called once
- B) Is never called
- C) Is cached
- D) May be called twice

<details><summary>Answer</summary>

**D.** Each use substitutes the fragment again.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does an attribute macro receive?

- A) The attribute arguments and the item
- B) The item only
- C) The name only
- D) Type-checked types

<details><summary>Answer</summary>

**A.** Two `TokenStream`s.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Does a macro know inferred types?

- A) Only with `syn`
- B) No, only tokens
- C) Yes
- D) Only in derive

<details><summary>Answer</summary>

**B.** Expansion precedes type checking.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which fragment stays transparent when forwarded?

- A) `ty`
- B) `pat`
- C) `tt`
- D) `expr`

<details><summary>Answer</summary>

**C.** The others become opaque.
→ [Expert theory](expert.en.md)

</details>
