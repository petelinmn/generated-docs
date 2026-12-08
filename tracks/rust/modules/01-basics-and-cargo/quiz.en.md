---
title: "Quiz: 01 · Basics and Cargo"
lang: en
track: rust
kind: module
doc: quiz
slug: 01-basics-and-cargo
part: 1
tags: [rust, cargo, types, control-flow]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Quiz: 01 · Basics and Cargo

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `let x = 5; x = 6;`:

- A) A warning
- B) A compile error
- C) `x` becomes 6
- D) A panic

<details><summary>Answer</summary>

**B.** `mut` is required.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `300_i32 as u8`:

- A) A panic
- B) A compile error
- C) 44
- D) 255

<details><summary>Answer</summary>

**C.** The low 8 bits are kept.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The type of the literal `10` with no hints:

- A) `i64`
- B) `u32`
- C) `usize`
- D) `i32`

<details><summary>Answer</summary>

**D.** It is the default.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `for i in 0..3` iterates:

- A) 0, 1, 2
- B) 0, 1, 2, 3
- C) 1, 2, 3
- D) 1, 2

<details><summary>Answer</summary>

**A.** The upper bound is excluded.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `u8` 255 + 1 under `cargo build` (debug):

- A) Undefined
- B) A panic
- C) 0
- D) 255

<details><summary>Answer</summary>

**B.** Overflow checks are on.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `255_u8.checked_add(1)`:

- A) 255
- B) A panic
- C) `None`
- D) `Some(0)`

<details><summary>Answer</summary>

**C.** Overflow becomes a value.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `7 % -2`:

- A) -1
- B) 3
- C) An error
- D) 1

<details><summary>Answer</summary>

**D.** The remainder takes the dividend's sign.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `0.1 + 0.2 == 0.3`:

- A) `false`
- B) `true`
- C) A compile error
- D) A panic

<details><summary>Answer</summary>

**A.** The binary representation is inexact.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `-1.9_f64 as i32`:

- A) A panic
- B) -1
- C) -2
- D) 0

<details><summary>Answer</summary>

**B.** The fraction is discarded.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `size_of::<char>()`:

- A) 2
- B) 8
- C) 4
- D) 1

<details><summary>Answer</summary>

**C.** A `char` holds any Unicode scalar.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A 2021-edition crate with a 2024 dependency:

- A) Will not build
- B) Require upgrading the crate
- C) Work only in release
- D) Work together

<details><summary>Answer</summary>

**D.** The edition is per crate.
→ [Expert theory](expert.en.md)

</details>
