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
updated: 2026-12-07
---

# Quiz: 17 · Macros

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `$($x:expr),+` on empty input:

- A) Substitutes `()`
- B) Does not match
- C) Gives an empty list
- D) Panics

<details><summary>Answer</summary>

**B.** `+` needs at least one.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A `($x:literal)` arm called with a variable:

- A) A panic
- B) Evaluates at build time
- C) A compile error
- D) Substitutes the value

<details><summary>Answer</summary>

**C.** A variable is not a literal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `square!(1 + 2)` with body `$x * $x`:

- A) 5
- B) 7
- C) An error
- D) 9

<details><summary>Answer</summary>

**D.** The `expr` fragment stays grouped.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A `let` whose name comes from the macro body:

- A) Is invisible to the caller
- B) Is visible
- C) Replaces the caller's variable
- D) Is a declaration error

<details><summary>Answer</summary>

**A.** Hygiene.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A macro defined below its use in the same file:

- A) A panic
- B) Is not found
- C) Works, like a function
- D) A warning

<details><summary>Answer</summary>

**B.** Textual scoping.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The argument `next()` in `if $a > $b { $a }`:

- A) Is never called
- B) Is cached
- C) May be called twice
- D) Is always called once

<details><summary>Answer</summary>

**C.** Each use substitutes the fragment again.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 What does an attribute macro receive?

- A) The item only
- B) The name only
- C) Type-checked types
- D) The attribute arguments and the item

<details><summary>Answer</summary>

**D.** Two `TokenStream`s.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Does a macro know inferred types?

- A) No, only tokens
- B) Yes
- C) Only in derive
- D) Only with `syn`

<details><summary>Answer</summary>

**A.** Expansion precedes type checking.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which fragment stays transparent when forwarded?

- A) `pat`
- B) `tt`
- C) `expr`
- D) `ty`

<details><summary>Answer</summary>

**B.** The others become opaque.
→ [Expert theory](expert.en.md)

</details>
