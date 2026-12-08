---
title: "Quiz: 02 · Slices, maps and strings"
lang: en
track: golang
kind: module
doc: quiz
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Quiz: 02 · Slices, maps and strings

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `a := [2]int{1,2}; b := a; b[0] = 9; a[0]`:

- A) An error
- B) `1`
- C) `9`
- D) `0`

<details><summary>Answer</summary>

**B.** Arrays are copied.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `len([]int{1,2,3}[1:2])`:

- A) `3`
- B) `0`
- C) `1`
- D) `2`

<details><summary>Answer</summary>

**C.** The upper bound is excluded.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Reading a missing key of `map[string]int`:

- A) A panic
- B) `nil`
- C) A compile error
- D) `0`

<details><summary>Answer</summary>

**D.** The zero value.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `len("é")` in UTF-8:

- A) `2`
- B) `1`
- C) `4`
- D) `0`

<details><summary>Answer</summary>

**A.** Bytes are counted.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `s := []int{1,2,3}; t := s[:2]; t = append(t, 9); s[2]`:

- A) A panic
- B) `9`
- C) `3`
- D) `2`

<details><summary>Answer</summary>

**B.** Capacity sufficed; the array is shared.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `s[1:3:3]` limits:

- A) The element type
- B) The number of copies
- C) The result's capacity
- D) The original's length

<details><summary>Answer</summary>

**C.** The next `append` allocates.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A function did `s = append(s, 1)` on its parameter. The caller sees:

- A) The new length
- B) `nil`
- C) A panic
- D) The old length

<details><summary>Answer</summary>

**D.** The header was copied.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `var m map[int]int; m[1] = 1`:

- A) A panic
- B) Creates the map
- C) Nothing
- D) A compile error

<details><summary>Answer</summary>

**A.** Use `make` or a literal.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `m["a"].x = 2` for `map[string]struct{x int}`:

- A) Silently changes a copy
- B) Does not compile
- C) Changes the field
- D) Panics

<details><summary>Answer</summary>

**B.** The value is not addressable.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which type cannot be a map key?

- A) `string`
- B) `struct{ a, b int }`
- C) `[]int`
- D) `[2]int`

<details><summary>Answer</summary>

**C.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `data[:10]` of 100 MB is kept for a long time:

- A) Only 10 bytes stay
- B) Memory is freed at once
- C) The slice becomes a copy
- D) The whole array stays in memory

<details><summary>Answer</summary>

**D.** Use `slices.Clone`.
→ [Expert theory](expert.en.md)

</details>
