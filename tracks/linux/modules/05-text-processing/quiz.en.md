---
title: "Quiz: Text processing"
lang: en
track: linux
kind: module
doc: quiz
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Quiz: Text processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What exit code does `grep` return when there are no matches?

- A) 127
- B) 1
- C) 0
- D) 2

<details><summary>Answer</summary>

**B.** 1 — no matches, 2 — an error, 0 — found.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why `sort` before `uniq -c`?

- A) To speed it up
- B) POSIX requires it for `-c`
- C) `uniq` collapses only adjacent lines
- D) `uniq` does not read stdin

<details><summary>Answer</summary>

**C.** On unsorted input equal lines stay separate.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to sort numbers ascending?

- A) `sort`
- B) `sort -r`
- C) `sort -u`
- D) `sort -n`

<details><summary>Answer</summary>

**D.** Without `-n`, `100` comes before `9`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `grep -c GET access.log` print?

- A) The number of lines with GET
- B) The lines themselves
- C) The number of GET occurrences
- D) Nothing

<details><summary>Answer</summary>

**A.** `-c` counts lines.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `sed -n '2,3p'` do?

- A) Prints everything but 2–3
- B) Prints lines 2 and 3
- C) Deletes lines 2 and 3
- D) Replaces 2 with 3

<details><summary>Answer</summary>

**B.** `-n` turns off auto-printing, `p` prints the selected.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `sed -i.bak` give?

- A) An error
- B) An edit without a copy
- C) An in-place edit and a `.bak` copy
- D) Only a copy

<details><summary>Answer</summary>

**C.** The suffix sets the backup name.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `NR>1` mean in `awk -F, 'NR>1 {…}'`?

- A) Process only the first line
- B) More than 1 field
- C) File number above 1
- D) Skip the first line (the header)

<details><summary>Answer</summary>

**D.** `NR` is the current record number.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to safely pass names with spaces to `xargs`?

- A) `find -print0 | xargs -0`
- B) `ls | xargs`
- C) `xargs -n1`
- D) Quote them in `ls`

<details><summary>Answer</summary>

**A.** A null byte cannot occur in a file name.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `jq '.missing'` print for an object without `missing`?

- A) `false`
- B) `null`
- C) An error
- D) An empty string

<details><summary>Answer</summary>

**B.** A missing field is `null`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does `echo aab | grep 'a+'` find nothing?

- A) `-v` is needed
- B) `-o` is needed
- C) In BRE `+` is a literal
- D) `grep` does not support `+`

<details><summary>Answer</summary>

**C.** Use `-E` or the GNU extension `\+`.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What happens after `sort nums > nums`?

- A) The file gets sorted
- B) `nums.bak` appears
- C) The command hangs
- D) The file becomes empty

<details><summary>Answer</summary>

**D.** The shell truncates the file before `sort` starts; use `sort -o`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does GNU `xargs` do on empty input without `-r`?

- A) Runs the command once
- B) Runs nothing
- C) Fails with an error
- D) Waits for input

<details><summary>Answer</summary>

**A.** `-r` (`--no-run-if-empty`) disables that run.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does `gensub` not work in `awk` on Ubuntu 26.04?

- A) Root is needed
- B) `awk` is mawk, and `gensub` exists only in gawk
- C) The function was removed from POSIX
- D) A `-g` flag is needed

<details><summary>Answer</summary>

**B.** Install `gawk` or use `gsub`.
→ [Expert theory](expert.en.md)

</details>
