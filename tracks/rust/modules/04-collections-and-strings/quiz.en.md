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
updated: 2026-12-08
---

# Quiz: 04 · Collections and strings

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `"héllo".len()`:

- A) 10
- B) 6
- C) 5
- D) 4

<details><summary>Answer</summary>

**B.** `é` takes 2 bytes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `let c = s[0];` for `s: String`:

- A) The first byte
- B) A panic
- C) A compile error
- D) The first character

<details><summary>Answer</summary>

**C.** Strings are not integer-indexable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `vec![1].get(5)`:

- A) A panic
- B) 0
- C) `Some(0)`
- D) `None`

<details><summary>Answer</summary>

**D.** `get` does not panic.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `a + &b` for two `String` values:

- A) `a` is moved
- B) Both are copied
- C) `b` is moved
- D) A compile error

<details><summary>Answer</summary>

**A.** `+` takes the left side by value.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `[1,2,1].dedup()` gives:

- A) `[1]`
- B) `[1,2,1]`
- C) `[1,2]`
- D) `[2]`

<details><summary>Answer</summary>

**B.** Only adjacent ones are removed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `counts.entry(k).or_insert(0)` returns:

- A) `Option`
- B) `bool`
- C) A `&mut` to the value
- D) A copy of the value

<details><summary>Answer</summary>

**C.** Hence `*… += 1`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `BinaryHeap::pop` returns:

- A) The smallest
- B) The first inserted
- C) The last inserted
- D) The greatest element

<details><summary>Answer</summary>

**D.** Use `Reverse` for a minimum.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `binary_search` did not find the value:

- A) `Err(insertion position)`
- B) `None`
- C) `Ok(0)`
- D) A panic

<details><summary>Answer</summary>

**A.** It is a `Result`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 To print a `HashMap` in a stable order:

- A) Insertion order is kept
- B) Sort, or use a `BTreeMap`
- C) It is already stable
- D) `shrink_to_fit`

<details><summary>Answer</summary>

**B.** `HashMap` order is unspecified.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `HashMap<f64, i32>`:

- A) Works without `NaN`
- B) Panics on `NaN`
- C) Cannot insert: no `Eq` or `Hash`
- D) Works normally

<details><summary>Answer</summary>

**C.** `NaN != NaN`.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Slicing a string inside a multi-byte character:

- A) A corrupted character
- B) An empty string
- C) Rounding to a boundary
- D) A panic

<details><summary>Answer</summary>

**D.** The UTF-8 invariant holds.
→ [Expert theory](expert.en.md)

</details>
