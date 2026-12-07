---
title: "Quiz: 10 · Closures and iterators"
lang: en
track: rust
kind: module
doc: quiz
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 10 · Closures and iterators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `into_iter()` on a `Vec<String>` yields:

- A) `&str`
- B) `String`
- C) `&String`
- D) `&mut String`

<details><summary>Answer</summary>

**B.** The vector is consumed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `(1..4).sum::<i32>()`:

- A) 3
- B) 24
- C) 6
- D) 10

<details><summary>Answer</summary>

**C.** 1 + 2 + 3.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A closure gives away a captured `String`:

- A) `Fn`
- B) `FnMut`
- C) It does not compile
- D) `FnOnce` only

<details><summary>Answer</summary>

**D.** There is nothing to give twice.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A `move` closure that only reads:

- A) Implements `Fn`
- B) Only `FnOnce`
- C) Only `FnMut`
- D) Nothing

<details><summary>Answer</summary>

**A.** The body decides the trait.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `collect::<BTreeMap<_,_>>()` with a repeated key:

- A) Both pairs
- B) The last value remains
- C) The first remains
- D) A panic

<details><summary>Answer</summary>

**B.** Insertion overwrites.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Two branches return different closures:

- A) `unsafe` is needed
- B) It is impossible
- C) `Box<dyn Fn>` is needed
- D) `impl Fn` suffices

<details><summary>Answer</summary>

**C.** `impl Fn` is a single type.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `size_of` a closure that captured two `u64` by value:

- A) 8
- B) 0
- C) 24
- D) 16

<details><summary>Answer</summary>

**D.** Two 8-byte fields.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `zip` of 6 and 3 elements yields:

- A) 3 pairs
- B) 6 pairs
- C) 9 pairs
- D) A panic

<details><summary>Answer</summary>

**A.** Until the shorter ends.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A closure mutates `job.runs` while `job.name` is read:

- A) `move` is needed
- B) Allowed
- C) A borrow error
- D) `RefCell` is needed

<details><summary>Answer</summary>

**B.** Only the field is captured.
→ [Expert theory](expert.en.md)

</details>
