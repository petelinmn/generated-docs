---
title: "Quiz: 09 · Lifetimes"
lang: en
track: rust
kind: module
doc: quiz
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 09 · Lifetimes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fn f(a: &str, b: &str) -> &str` without annotations:

- A) Compiles by copying
- B) Does not compile
- C) Takes `a`'s lifetime
- D) Takes `'static`

<details><summary>Answer</summary>

**B.** The rules cannot pick a source.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `fn f(s: &str) -> &str`:

- A) An error
- B) The result owns its data
- C) The result is tied to `s`
- D) The result is `'static`

<details><summary>Answer</summary>

**C.** Elision rule two.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The type of a string literal:

- A) `String`
- B) `&str` bounded by the function
- C) `char[]`
- D) `&'static str`

<details><summary>Answer</summary>

**D.** It lives in the binary.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Does `String` satisfy `T: 'static`?

- A) Yes
- B) No
- C) Only constants
- D) Only in a `Box`

<details><summary>Answer</summary>

**A.** It borrows nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `fn peek(&mut self) -> &str` on `Parser<'a>`:

- A) The declaration fails
- B) The result keeps `self` borrowed
- C) The result lives `'a`
- D) The result is `'static`

<details><summary>Answer</summary>

**B.** Elision picks `self`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A thread must read a local `Vec` without copying:

- A) `'static` on the variable
- B) `unsafe` is required
- C) `thread::scope`
- D) `thread::spawn` with `&`

<details><summary>Answer</summary>

**C.** The scope guarantees completion.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A struct with a `&'a str` field:

- A) Copies the string
- B) Extends the string's life
- C) Requires `Rc`
- D) Cannot outlive the string

<details><summary>Answer</summary>

**D.** It is a borrow.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Pushing a temporary reference into a `Vec<&'static str>` via `&mut`:

- A) Forbidden by invariance
- B) Allowed
- C) Copied to static memory
- D) Panics on read

<details><summary>Answer</summary>

**A.** Otherwise a dangling reference appears.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `'long: 'short` means:

- A) It is type inheritance
- B) `'long` outlives `'short`
- C) `'short` outlives `'long`
- D) They are equal

<details><summary>Answer</summary>

**B.** Read left to right.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A struct referring to its own field:

- A) Just needs `'static`
- B) Done with `derive`
- C) Cannot be expressed with plain references
- D) Just needs `'a`

<details><summary>Answer</summary>

**C.** A move would invalidate it.
→ [Expert theory](expert.en.md)

</details>
