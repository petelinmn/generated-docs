---
title: "Quiz: ripgrep"
lang: en
track: linux
kind: library
doc: quiz
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Quiz: ripgrep

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `rg TODO` without paths do?

- A) Fails
- B) Searches the current directory recursively
- C) Searches stdin only
- D) Searches the whole disk

<details><summary>Answer</summary>

**B.** Unlike `grep` without `-r`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which option restricts to Python files?

- A) `--python`
- B) `-x py`
- C) `-t py`
- D) `-p`

<details><summary>Answer</summary>

**C.** Or `-g '*.py'`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `-C2` show?

- A) Two matches
- B) Two files
- C) Two columns
- D) Two lines of context around

<details><summary>Answer</summary>

**D.** `-A` and `-B` are after or before only.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A gitignored file is not found. What to add?

- A) `-u`
- B) `-i`
- C) `-w`
- D) `-F`

<details><summary>Answer</summary>

**A.** `-u` equals `--no-ignore`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `rg -o 'v(\\d+)' -r '$1'` print?

- A) Nothing
- B) Only the digits of matches
- C) The whole line
- D) It changes files

<details><summary>Answer</summary>

**B.** `$1` is the first group.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to exclude tests?

- A) `-t !tests`
- B) `--skip tests`
- C) `-g '!tests/**'`
- D) `-v tests`

<details><summary>Answer</summary>

**C.** `-v` inverts line matching.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `-U` do?

- A) Turns Unicode off
- B) Unique lines
- C) Updates
- D) Multiline search

<details><summary>Answer</summary>

**D.** Otherwise `\\n` in the pattern is rejected.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 An invalid regex gives exit code:

- A) 2
- B) 1
- C) 0
- D) 127

<details><summary>Answer</summary>

**A.** 1 just means not found.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does the default engine lack backreferences?

- A) Because of licensing
- B) To guarantee linear time
- C) Because of Unicode
- D) It is a bug

<details><summary>Answer</summary>

**B.** Use `-P` for them.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `rg x | head` and `rg x` in a terminal differ in format because:

- A) A cache
- B) Different versions
- C) `rg` detects the output is not a terminal
- D) `head` alters data

<details><summary>Answer</summary>

**C.** Set options explicitly in scripts.
→ [Expert theory](expert.en.md)

</details>
