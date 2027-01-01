---
title: "Quiz: 09 · An interface in the terminal"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 09-tui
part: 3
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · An interface in the terminal

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is kept between frames?

- A) widgets
- B) the state of the program
- C) drawn lines
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is raw mode for?

- A) for color
- B) for keys to come at once and not be printed
- C) for speed
- D) for Unicode

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Where to change the list of products?

- A) in `draw`
- B) in the event handler
- C) in the widget
- D) in `main` after the exit

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is `println!` harmful in the screen mode?

- A) it is slow
- B) it spoils the frame that ratatui remembers differently
- C) it panics
- D) it does nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why may one key work twice in Windows?

<details>
<summary>Answer</summary>


A press and a release come; take only presses. → [Basics](basics.en.md)


</details>

## 6. 🟡 A hint line is needed at the bottom, the rest is a list. The constraints:

- A) `Percentage(90)`, `Percentage(10)`
- B) `Fill(1)`, `Length(1)`
- C) `Length(1)`, `Length(1)`
- D) `Max(1)`, `Max(1)`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Loading from the network takes 3 seconds. Where to do it?

- A) in `draw`
- B) in `on_key`
- C) in a separate thread with a channel
- D) before the start of the program

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A program draws in a loop without waiting. The consequence:

- A) flicker
- B) a core is 100% busy
- C) a panic
- D) a memory leak

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why are the cursor position and the text length different numbers?

<details>
<summary>Answer</summary>


There are bytes in memory and columns on the screen: "й" is two bytes and one column, a hieroglyph is three bytes and two columns. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What goes to the terminal after a frame without changes?

- A) the whole screen
- B) only service bytes
- C) the line with the cursor
- D) half of the screen

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 After a crash the terminal does not show the input. Why and how to repair it?

<details>
<summary>Answer</summary>


Raw mode remained: the program left through `process::exit` or was killed. The command `reset`. → [Expert](expert.en.md)


</details>

## 12. 🔴 What is the use of the enum `Mode` instead of flags `is_filter`, `is_confirm`?

<details>
<summary>Answer</summary>


Both flags at once are an impossible state that would have to be checked; the enum excludes it and keeps the data of the mode. → [Expert](expert.en.md)


</details>
