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
updated: 2026-12-07
---

# Quiz: 02 · Slices, maps and strings

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `len([]int{1,2,3}[1:2])`:

- A) `0`
- B) `1`
- C) `2`
- D) `3`

<details><summary>Answer</summary>

**B.** The upper bound is excluded.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Reading a missing key of `map[string]int`:

- A) `nil`
- B) A compile error
- C) `0`
- D) A panic

<details><summary>Answer</summary>

**C.** The zero value.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `len("é")` in UTF-8:

- A) `1`
- B) `4`
- C) `0`
- D) `2`

<details><summary>Answer</summary>

**D.** Bytes are counted.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `s := []int{1,2,3}; t := s[:2]; t = append(t, 9); s[2]`:

- A) `9`
- B) `3`
- C) `2`
- D) A panic

<details><summary>Answer</summary>

**A.** Capacity sufficed; the array is shared.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `s[1:3:3]` limits:

- A) The number of copies
- B) The result's capacity
- C) The original's length
- D) The element type

<details><summary>Answer</summary>

**B.** The next `append` allocates.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A function did `s = append(s, 1)` on its parameter. The caller sees:

- A) `nil`
- B) A panic
- C) The old length
- D) The new length

<details><summary>Answer</summary>

**C.** The header was copied.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `var m map[int]int; m[1] = 1`:

- A) Creates the map
- B) Nothing
- C) A compile error
- D) A panic

<details><summary>Answer</summary>

**D.** Use `make` or a literal.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `m["a"].x = 2` for `map[string]struct{x int}`:

- A) Does not compile
- B) Changes the field
- C) Panics
- D) Silently changes a copy

<details><summary>Answer</summary>

**A.** The value is not addressable.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which type cannot be a map key?

- A) `struct{ a, b int }`
- B) `[]int`
- C) `[2]int`
- D) `string`

<details><summary>Answer</summary>

**B.** Slices are not comparable.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `data[:10]` of 100 MB is kept for a long time:

- A) Memory is freed at once
- B) The slice becomes a copy
- C) The whole array stays in memory
- D) Only 10 bytes stay

<details><summary>Answer</summary>

**C.** Use `slices.Clone`.
→ [Expert theory](expert.en.md)

</details>
