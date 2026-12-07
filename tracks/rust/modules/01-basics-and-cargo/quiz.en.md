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
updated: 2026-12-07
---

# Quiz: 01 · Basics and Cargo

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `300_i32 as u8`:

- A) A compile error
- B) 44
- C) 255
- D) A panic

<details><summary>Answer</summary>

**B.** The low 8 bits are kept.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The type of the literal `10` with no hints:

- A) `u32`
- B) `usize`
- C) `i32`
- D) `i64`

<details><summary>Answer</summary>

**C.** It is the default.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `for i in 0..3` iterates:

- A) 0, 1, 2, 3
- B) 1, 2, 3
- C) 1, 2
- D) 0, 1, 2

<details><summary>Answer</summary>

**D.** The upper bound is excluded.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `u8` 255 + 1 under `cargo build` (debug):

- A) A panic
- B) 0
- C) 255
- D) Undefined

<details><summary>Answer</summary>

**A.** Overflow checks are on.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `255_u8.checked_add(1)`:

- A) A panic
- B) `None`
- C) `Some(0)`
- D) 255

<details><summary>Answer</summary>

**B.** Overflow becomes a value.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `7 % -2`:

- A) 3
- B) An error
- C) 1
- D) -1

<details><summary>Answer</summary>

**C.** The remainder takes the dividend's sign.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `0.1 + 0.2 == 0.3`:

- A) `true`
- B) A compile error
- C) A panic
- D) `false`

<details><summary>Answer</summary>

**D.** The binary representation is inexact.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `-1.9_f64 as i32`:

- A) -1
- B) -2
- C) 0
- D) A panic

<details><summary>Answer</summary>

**A.** The fraction is discarded.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `size_of::<char>()`:

- A) 8
- B) 4
- C) 1
- D) 2

<details><summary>Answer</summary>

**B.** A `char` holds any Unicode scalar.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A 2021-edition crate with a 2024 dependency:

- A) Require upgrading the crate
- B) Work only in release
- C) Work together
- D) Will not build

<details><summary>Answer</summary>

**C.** The edition is per crate.
→ [Expert theory](expert.en.md)

</details>
