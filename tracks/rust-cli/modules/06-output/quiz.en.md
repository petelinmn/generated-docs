---
title: "Quiz: 06 · Output"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 06-output
part: 2
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Output

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a program find out that a person reads its output?

- A) by the user name
- B) `stdout().is_terminal()`
- C) by the `USER` variable
- D) it cannot

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `^[[32m` appeared in a file. The reason:

- A) the encoding
- B) color was printed without checking the terminal
- C) a disk error
- D) a table

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Which format is more convenient to process as it arrives?

- A) JSON as one array
- B) JSON Lines
- C) a table
- D) the `Debug` form

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `NO_COLOR=1` means:

- A) a black and white terminal
- B) a request not to use color
- C) an error
- D) one color

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why can the fields of JSON not be renamed?

<details>
<summary>Answer</summary>


Other people's scripts already rely on them: it is a public interface. → [Basics](basics.en.md)


</details>

## 6. 🟡 Where does `indicatif` draw by default?

- A) stdout
- B) stderr if it is a terminal
- C) a file
- D) `/dev/null`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `format!("{:<6}", "お茶")` adds:

- A) 4 spaces, and it becomes 8 columns on the screen
- B) 2 spaces
- C) 0 spaces
- D) 6 spaces

<details>
<summary>Answer</summary>


**A.** Two `char` but four columns. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The user left `less` without reading to the end. What about the program?

- A) it is an error, code 1
- B) `BrokenPipe`, which has to be treated as normal
- C) nothing
- D) a hang

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why must an important warning not be printed only through `bar.println`?

<details>
<summary>Answer</summary>


Without a terminal the bar is hidden and the message disappears. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What is dangerous about printing a file name as is?

- A) nothing
- B) the terminal executes control characters
- C) an overflow
- D) a memory leak

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why are the 16 basic colors often better than 24-bit ones?

<details>
<summary>Answer</summary>


They are taken from the theme of the user and are readable on their background. → [Expert](expert.en.md)


</details>

## 12. 🔴 Two `write!` from two threads got mixed in one line. How to fix it?

<details>
<summary>Answer</summary>


Assemble the string and output it in one call, or hold `lock()`. → [Expert](expert.en.md)


</details>
