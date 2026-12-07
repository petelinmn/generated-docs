---
title: "Quiz: jq"
lang: en
track: linux
kind: library
doc: quiz
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Quiz: jq

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `jq '.shop'` print for `{"shop":"demo"}`?

- A) `null`
- B) `"demo"`
- C) `demo`
- D) `{"shop":"demo"}`

<details><summary>Answer</summary>

**B.** Without `-r` strings are quoted.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to get an array length?

- A) `.size`
- B) `len`
- C) `length`
- D) `count()`

<details><summary>Answer</summary>

**C.** `.orders | length`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `|` do?

- A) Logical or
- B) String concatenation
- C) Merges arrays
- D) Passes the result to the next filter

<details><summary>Answer</summary>

**D.** Logical or is `or`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `.orders[-1]` is:

- A) The last element
- B) An error
- C) The first
- D) All but the first

<details><summary>Answer</summary>

**A.** Negative indices count from the end.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `false // "d"` return?

- A) An error
- B) `"d"`
- C) `false`
- D) `null`

<details><summary>Answer</summary>

**B.** `//` replaces `false` too.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to pass a number from a variable?

- A) `"$N"` inside the program
- B) `--num`
- C) `--argjson n "$N"`
- D) `--arg n "$N"`

<details><summary>Answer</summary>

**C.** `--arg` would give a string.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `-s` for?

- A) Sort keys
- B) Quiet mode
- C) Raw strings
- D) Collect all inputs into one array

<details><summary>Answer</summary>

**D.** `-S` sorts keys.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `-e` do?

- A) Exit code depends on the result
- B) Runs a program file
- C) Escapes
- D) Suppresses errors

<details><summary>Answer</summary>

**A.** `false` and `null` give code 1.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `.id + 0` change a large integer?

- A) Because of the locale
- B) Arithmetic is done in double precision
- C) A parser bug
- D) `+` concatenates

<details><summary>Answer</summary>

**B.** Keep identifiers as strings.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to aggregate a large stream without loading it?

- A) `group_by`
- B) `sort_by`
- C) `reduce inputs` with `-n`
- D) `-s` and `add`

<details><summary>Answer</summary>

**C.** `-s` reads everything.
→ [Expert theory](expert.en.md)

</details>
