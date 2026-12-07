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
updated: 2026-12-07
---

# Quiz: 09 · Lifetimes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fn f(s: &str) -> &str`:

- A) The result owns its data
- B) The result is tied to `s`
- C) The result is `'static`
- D) An error

<details><summary>Answer</summary>

**B.** Elision rule two.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The type of a string literal:

- A) `&str` bounded by the function
- B) `char[]`
- C) `&'static str`
- D) `String`

<details><summary>Answer</summary>

**C.** It lives in the binary.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Does `String` satisfy `T: 'static`?

- A) No
- B) Only constants
- C) Only in a `Box`
- D) Yes

<details><summary>Answer</summary>

**D.** It borrows nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `fn peek(&mut self) -> &str` on `Parser<'a>`:

- A) The result keeps `self` borrowed
- B) The result lives `'a`
- C) The result is `'static`
- D) The declaration fails

<details><summary>Answer</summary>

**A.** Elision picks `self`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A thread must read a local `Vec` without copying:

- A) `unsafe` is required
- B) `thread::scope`
- C) `thread::spawn` with `&`
- D) `'static` on the variable

<details><summary>Answer</summary>

**B.** The scope guarantees completion.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A struct with a `&'a str` field:

- A) Extends the string's life
- B) Requires `Rc`
- C) Cannot outlive the string
- D) Copies the string

<details><summary>Answer</summary>

**C.** It is a borrow.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Pushing a temporary reference into a `Vec<&'static str>` via `&mut`:

- A) Allowed
- B) Copied to static memory
- C) Panics on read
- D) Forbidden by invariance

<details><summary>Answer</summary>

**D.** Otherwise a dangling reference appears.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `'long: 'short` means:

- A) `'long` outlives `'short`
- B) `'short` outlives `'long`
- C) They are equal
- D) It is type inheritance

<details><summary>Answer</summary>

**A.** Read left to right.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A struct referring to its own field:

- A) Done with `derive`
- B) Cannot be expressed with plain references
- C) Just needs `'a`
- D) Just needs `'static`

<details><summary>Answer</summary>

**B.** A move would invalidate it.
→ [Expert theory](expert.en.md)

</details>
