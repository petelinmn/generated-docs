---
title: "Quiz: 08 · Testing tools"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [rust, cli, testing, assert-cmd, snapshot-testing]
versions: "Rust 1.101, assert_cmd 2, insta 1"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Testing tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why should a function accept `impl BufRead` instead of a path?

- A) faster
- B) the input in a test is a string in memory, and stdin works the same way
- C) `lines()` requires it
- D) less code in `main`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What can only a test that runs the binary do?

- A) check a sum
- B) check the exit code and the separation of stdout and stderr
- C) check an error of parsing a line
- D) work fast

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does a test need a temporary folder?

- A) it is faster
- B) tests run at the same time and must not share files
- C) otherwise `assert_cmd` does not work
- D) for access permissions

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to find the binary in a test?

- A) `target/debug/shop`
- B) `cargo_bin_cmd!("shop")`
- C) `which shop`
- D) install it into the system

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why check that stderr is empty?

<details>
<summary>Answer</summary>


To notice a warning or a debug print that has appeared. → [Basics](basics.en.md)


</details>

## 6. 🟡 The output has the time of work. How to compare a snapshot?

- A) impossible
- B) replace it with a filter
- C) accept the snapshot every time
- D) run at night

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 On a colleague's machine a test fails because of their `~/.config/shop`. The solution:

- A) delete their file
- B) give the tool its own environment in the test
- C) skip the test
- D) remove the support of settings

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What are changed snapshots accepted with?

- A) `cargo test --fix`
- B) `cargo insta review`
- C) editing all the files by hand
- D) `git add`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A test fails sometimes: lines come in another order. What to check?

<details>
<summary>Answer</summary>


Output from a `HashMap`, `read_dir` or several threads: the order is not defined, sort it. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The "print and read" test passed, but 1.5 is read as 1.05. Why?

- A) few cases
- B) printing errs in the same way, and the errors cancel out
- C) `proptest` is broken
- D) an overflow

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 How to check that the tool calls `git` with the needed arguments without touching the real git?

<details>
<summary>Answer</summary>


Substitute your own program through `PATH` or a variable and check the arguments it wrote down. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why does colored output not appear in a test and what to do?

<details>
<summary>Answer</summary>


stdout is a pipe. Enable `CLICOLOR_FORCE` or `--color=always`, and check the decision with a pure function. → [Expert](expert.en.md)


</details>
