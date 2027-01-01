---
title: "Quiz: 01 · The first tool"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The first tool

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many arguments does a program see in `shop add "green tea"`, not counting the name?

- A) one
- B) two
- C) three
- D) four

<details>
<summary>Answer</summary>


**B.** The quotes joined the words. → [Basics](basics.en.md)


</details>

## 2. 🟢 Where to write "file not found"?

- A) stdout
- B) stderr
- C) a log file nearby
- D) nowhere, the code is enough

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Which code to return if the user forgot a required argument?

- A) 0
- B) 2
- C) 101
- D) −1

<details>
<summary>Answer</summary>


**B.** 101 is a panic. → [Basics](basics.en.md)


</details>

## 4. 🟢 What gets into `out.txt` after `shop tea lamp > out.txt`?

- A) everything visible on the screen
- B) only stdout
- C) only stderr
- D) the exit code

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 `cargo run --verbose tea`: why did the program not see `--verbose`?

<details>
<summary>Answer</summary>


Cargo took it. `cargo run -- --verbose tea` is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 `main` returned `Err(error)`. What does the user see?

- A) nothing
- B) the debug form of the error and code 1
- C) the `Display` text and code 2
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A tool panics on `shop | head`. The cause?

- A) little memory
- B) `println!` panics when the pipe is closed
- C) `head` is incompatible with Rust
- D) there is no `flush`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 With what to read a path argument so as to accept any file name?

- A) `args()`
- B) `args_os()`
- C) `env::var`
- D) `stdin`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why should a program know whether its output is a terminal?

<details>
<summary>Answer</summary>


To turn on color and progress only for a person and not to spoil files and pipes. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does code 137 mean?

- A) a parsing error
- B) killed by signal 9 (SIGKILL)
- C) no permissions
- D) a panic

<details>
<summary>Answer</summary>


**B.** 128 + 9; a frequent cause is a lack of memory. → [Expert](expert.en.md)


</details>

## 11. 🔴 After `process::exit(1)` deep in the code a temporary file remained. Why?

<details>
<summary>Answer</summary>


`exit` does not run destructors, and the removal was in `Drop`. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to remove a file named `-rf`, and what does argument parsing have to do with it?

<details>
<summary>Answer</summary>


`rm -- -rf` or `rm ./-rf`. After `--` a program must treat everything as positional. → [Expert](expert.en.md)


</details>
