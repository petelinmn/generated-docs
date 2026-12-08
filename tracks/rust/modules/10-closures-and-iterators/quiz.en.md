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
updated: 2026-12-08
---

# Quiz: 10 · Closures and iterators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `v.iter().map(|x| x * 2);` with no consumer:

- A) Panics
- B) Computes nothing
- C) Modifies `v`
- D) Returns a `Vec`

<details><summary>Answer</summary>

**B.** Adapters are lazy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `into_iter()` on a `Vec<String>` yields:

- A) `&mut String`
- B) `&str`
- C) `String`
- D) `&String`

<details><summary>Answer</summary>

**C.** The vector is consumed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `(1..4).sum::<i32>()`:

- A) 10
- B) 3
- C) 24
- D) 6

<details><summary>Answer</summary>

**D.** 1 + 2 + 3.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A closure gives away a captured `String`:

- A) `FnOnce` only
- B) `Fn`
- C) `FnMut`
- D) It does not compile

<details><summary>Answer</summary>

**A.** There is nothing to give twice.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `move` closure that only reads:

- A) Nothing
- B) Implements `Fn`
- C) Only `FnOnce`
- D) Only `FnMut`

<details><summary>Answer</summary>

**B.** The body decides the trait.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `collect::<BTreeMap<_,_>>()` with a repeated key:

- A) A panic
- B) Both pairs
- C) The last value remains
- D) The first remains

<details><summary>Answer</summary>

**C.** Insertion overwrites.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Two branches return different closures:

- A) `impl Fn` suffices
- B) `unsafe` is needed
- C) It is impossible
- D) `Box<dyn Fn>` is needed

<details><summary>Answer</summary>

**D.** `impl Fn` is a single type.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `size_of` a closure that captured two `u64` by value:

- A) 16
- B) 8
- C) 0
- D) 24

<details><summary>Answer</summary>

**A.** Two 8-byte fields.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `zip` of 6 and 3 elements yields:

- A) A panic
- B) 3 pairs
- C) 6 pairs
- D) 9 pairs

<details><summary>Answer</summary>

**B.** Until the shorter ends.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A closure mutates `job.runs` while `job.name` is read:

- A) `RefCell` is needed
- B) `move` is needed
- C) Allowed
- D) A borrow error

<details><summary>Answer</summary>

**C.** Only the field is captured.
→ [Expert theory](expert.en.md)

</details>
