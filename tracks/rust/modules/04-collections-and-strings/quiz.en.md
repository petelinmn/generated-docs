---
title: "Quiz: 04 · Collections and strings"
lang: en
track: rust
kind: module
doc: quiz
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 04 · Collections and strings

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `let c = s[0];` for `s: String`:

- A) A panic
- B) A compile error
- C) The first character
- D) The first byte

<details><summary>Answer</summary>

**B.** Strings are not integer-indexable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `vec![1].get(5)`:

- A) 0
- B) `Some(0)`
- C) `None`
- D) A panic

<details><summary>Answer</summary>

**C.** `get` does not panic.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `a + &b` for two `String` values:

- A) Both are copied
- B) `b` is moved
- C) A compile error
- D) `a` is moved

<details><summary>Answer</summary>

**D.** `+` takes the left side by value.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `[1,2,1].dedup()` gives:

- A) `[1,2,1]`
- B) `[1,2]`
- C) `[2]`
- D) `[1]`

<details><summary>Answer</summary>

**A.** Only adjacent ones are removed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `counts.entry(k).or_insert(0)` returns:

- A) `bool`
- B) A `&mut` to the value
- C) A copy of the value
- D) `Option`

<details><summary>Answer</summary>

**B.** Hence `*… += 1`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `BinaryHeap::pop` returns:

- A) The first inserted
- B) The last inserted
- C) The greatest element
- D) The smallest

<details><summary>Answer</summary>

**C.** Use `Reverse` for a minimum.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `binary_search` did not find the value:

- A) `None`
- B) `Ok(0)`
- C) A panic
- D) `Err(insertion position)`

<details><summary>Answer</summary>

**D.** It is a `Result`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 To print a `HashMap` in a stable order:

- A) Sort, or use a `BTreeMap`
- B) It is already stable
- C) `shrink_to_fit`
- D) Insertion order is kept

<details><summary>Answer</summary>

**A.** `HashMap` order is unspecified.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `HashMap<f64, i32>`:

- A) Panics on `NaN`
- B) Cannot insert: no `Eq` or `Hash`
- C) Works normally
- D) Works without `NaN`

<details><summary>Answer</summary>

**B.** `NaN != NaN`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Slicing a string inside a multi-byte character:

- A) An empty string
- B) Rounding to a boundary
- C) A panic
- D) A corrupted character

<details><summary>Answer</summary>

**C.** The UTF-8 invariant holds.
→ [Expert theory](expert.en.md)

</details>
