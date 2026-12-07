---
title: "Quiz: fzf"
lang: en
track: linux
kind: library
doc: quiz
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Quiz: fzf

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does fzf take the list in `ls | fzf`?

- A) From a config file
- B) From stdin
- C) From history
- D) From arguments

<details><summary>Answer</summary>

**B.** It is an ordinary filter.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `-f` do?

- A) Forces a choice
- B) Enables preview
- C) Non-interactive filtering
- D) Reads a file

<details><summary>Answer</summary>

**C.** Useful in scripts.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which query finds lines ending in `.md`?

- A) `^.md`
- B) `!.md`
- C) `*.md`
- D) `.md$`

<details><summary>Answer</summary>

**D.** `$` is the end of line.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a space in a query mean?

- A) Logical AND
- B) OR
- C) A literal space
- D) End of query

<details><summary>Answer</summary>

**A.** OR is `|`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Does the query `Read` match `readme`?

- A) Only in zsh
- B) No: a capital makes it case-sensitive
- C) Yes, always
- D) Only with `-e`

<details><summary>Answer</summary>

**B.** This is smart case.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to search only the second field?

- A) `-2`
- B) `--col 2`
- C) `--nth 2`
- D) `--field 2`

<details><summary>Answer</summary>

**C.** Together with `--delimiter`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does exit code 130 mean?

- A) No match
- B) Option error
- C) Success
- D) The user cancelled

<details><summary>Answer</summary>

**D.** `Esc` or `Ctrl+c`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `FZF_DEFAULT_COMMAND` set?

- A) The command producing the list without stdin
- B) Keys
- C) Colours
- D) The editor

<details><summary>Answer</summary>

**A.** Options are in `FZF_DEFAULT_OPTS`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is unquoted `vim $(fzf)` risky?

- A) Root is needed
- B) A name with a space splits into several
- C) fzf returns garbage
- D) vim refuses a path

<details><summary>Answer</summary>

**B.** Write `"$(fzf)"`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A cron script with interactive fzf:

- A) Picks everything
- B) Shows a window
- C) Fails: there is no terminal
- D) Picks the first

<details><summary>Answer</summary>

**C.** Use `--filter`.
→ [Expert theory](expert.en.md)

</details>
