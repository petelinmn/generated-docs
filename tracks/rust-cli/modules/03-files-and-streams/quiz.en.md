---
title: "Quiz: 03 · Files and streams"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Files and streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A log of 20 GB has to be filtered. How to read it?

- A) `fs::read_to_string`
- B) `BufReader` and lines
- C) `fs::read`
- D) byte by byte from a `File`

<details>
<summary>Answer</summary>


**B.** A and C take 20 GB of memory, D makes a kernel call for every byte. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does the file name `-` mean by convention?

- A) a file with this name
- B) stdin
- C) skip the argument
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `File::create` do with an existing file?

- A) an error
- B) erases the content
- C) appends to the end
- D) creates a copy

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `BufWriter` for?

- A) it encrypts the output
- B) it collects small writes into a large one
- C) it writes in the background
- D) it checks UTF-8

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does `lines()` return a `Result` on every line?

<details>
<summary>Answer</summary>


Reading goes along with the loop: a disk error or wrong UTF-8 may occur on any line. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is a temporary file created in the same folder?

- A) it is faster
- B) a rename is atomic only within one file system
- C) `tempfile` requires it
- D) for access permissions

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The loop `while reader.read_line(&mut line)? > 0` without `clear()`:

- A) reads the first line many times
- B) accumulates the whole file in `line`
- C) does not compile
- D) skips lines

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `File::lock` protects:

- A) from any programs
- B) from programs that take the lock too
- C) from reading
- D) from deletion

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How is `filter_entry` better than an ordinary `filter`?

<details>
<summary>Answer</summary>


It does not enter a rejected folder, while `filter` would walk everything and only hide the result. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `read` returned 100 with a buffer of 4096. This is:

- A) the end of the file
- B) a usual thing: read on until zero
- C) an error
- D) a damaged file

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A report was not written to a full disk, and the program returned 0. Where to look?

<details>
<summary>Answer</summary>


`BufWriter` was destroyed without `flush()`: the error of the last write was swallowed. → [Expert](expert.en.md)


</details>

## 12. 🔴 The column `name` is not found though it is the first in a file from Windows. Why?

<details>
<summary>Answer</summary>


There is a BOM mark `\u{feff}` before it. → [Expert](expert.en.md)


</details>
