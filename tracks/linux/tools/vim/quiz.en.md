---
title: "Quiz: Vim"
lang: en
track: linux
kind: library
doc: quiz
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Quiz: Vim

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which key returns to normal mode?

- A) `Tab`
- B) `Esc`
- C) `Enter`
- D) `q`

<details><summary>Answer</summary>

**B.** From any mode.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Save and quit:

- A) `:x!q`
- B) `Ctrl+c`
- C) `:wq`
- D) `:q!`

<details><summary>Answer</summary>

**C.** `:q!` quits without saving.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `u` do?

- A) Uppercases the line
- B) Reloads the file
- C) Moves up
- D) Undoes a change

<details><summary>Answer</summary>

**D.** Redo with `Ctrl+r`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to search forward?

- A) `/word`
- B) `?word`
- C) `:find word`
- D) `grep`

<details><summary>Answer</summary>

**A.** `?` searches backward.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `:s/a/b/` changes:

- A) Nothing
- B) The first occurrence in the current line
- C) The whole file
- D) All occurrences in the line

<details><summary>Answer</summary>

**B.** `%` and `g` are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `di(` delete?

- A) The line
- B) A word
- C) The text inside parentheses
- D) Parentheses and content

<details><summary>Answer</summary>

**C.** `da(` would take the parentheses too.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The command `:g/^#/d`:

- A) Replaces `#` with `d`
- B) Searches for `d`
- C) Removes all `#`
- D) Deletes lines starting with `#`

<details><summary>Answer</summary>

**D.** `:g` applies a command to matching lines.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `:set paste`?

- A) So pasted text gets no extra indentation
- B) To enable `p`
- C) For the system clipboard
- D) For substitution

<details><summary>Answer</summary>

**A.** It disables auto-indent while pasting.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The terminal stopped responding after `Ctrl+s`. What to press?

- A) `Ctrl+d`
- B) `Ctrl+q`
- C) `Ctrl+z`
- D) `:q!`

<details><summary>Answer</summary>

**B.** It is terminal flow control.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A file was opened without write permission. How to save?

- A) `:set write`
- B) `:sudo w`
- C) `:w !sudo tee %`
- D) `:wq`

<details><summary>Answer</summary>

**C.** The buffer is piped to `tee` run as root.
→ [Expert theory](expert.en.md)

</details>
