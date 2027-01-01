---
title: "Quiz: 11 · Distribution"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Distribution

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `GLIBC_2.39 not found` on a server. The reason:

- A) no Rust
- B) the file was built with a newer C library
- C) no permissions
- D) another processor

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does the target `x86_64-unknown-linux-musl` give?

- A) a file for macOS
- B) a static file without external libraries
- C) a debug build
- D) a lower compilation speed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why `cargo install shop --locked`?

- A) a ban on deletion
- B) the dependency versions from the author's `Cargo.lock`
- C) installation for all users
- D) a signature

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The option `--format` was renamed. Which number of the version grows?

- A) the first
- B) the second
- C) the third
- D) none

<details>
<summary>Answer</summary>


**A.** Other people's scripts break. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why show the commit in `--version`?

<details>
<summary>Answer</summary>


A complaint at once makes clear which code exactly the user has, even if the build is not from a release. → [Basics](basics.en.md)


</details>

## 6. 🟡 What are shell completions built from?

- A) from the README
- B) from the `Command` description of clap
- C) from the history of commands
- D) from the man page

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is lost with `panic = "abort"` and `strip`?

- A) exit codes
- B) destructors on a panic and names in the stack
- C) colors
- D) arguments

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `SHA256SUMS` lies next to the archive on the same site. What does it protect from?

- A) a hacked site
- B) damage during the download
- C) viruses
- D) an old version

<details>
<summary>Answer</summary>


**B.** An intruder replaces both files. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is the release created by a separate job after all the builds?

<details>
<summary>Answer</summary>


The builds of platforms do not end at the same time, and any may fail: the release appears when all the files exist. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `"v1.10.0" > "v1.9.3"` for strings is:

- A) true
- B) false
- C) a compile error
- D) depends on the OS

<details>
<summary>Answer</summary>


**B.** The character `1` is less than `9`. Compare numbers. → [Expert](expert.en.md)


</details>

## 11. 🔴 A function does not exist in Windows. `cfg!` or `#[cfg]`?

<details>
<summary>Answer</summary>


`#[cfg]`: the code has to be excluded before compilation, `cfg!` compiles both branches. → [Expert](expert.en.md)


</details>

## 12. 🔴 A vulnerability in a TLS library was found in a statically built tool. What to do?

<details>
<summary>Answer</summary>


Update the dependency and release a new version: an update of the user's system will not help. → [Expert](expert.en.md)


</details>
