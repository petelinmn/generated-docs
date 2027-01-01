---
title: "Quiz: 10 · Performance of a tool"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Performance of a tool

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A tool is slow. The first step:

- A) add threads
- B) build with `--release` and measure
- C) rewrite on bytes
- D) buy a processor

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why are 100,000 small writes without a buffer slow?

- A) much disk space
- B) each is a trip to the kernel
- C) the strings are long
- D) the encoding

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `if !seen.contains(x)` for a `Vec` on a million lines. The problem:

- A) memory
- B) quadratic time
- C) order
- D) no problem

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A run takes 60 ms and is called by hand. Does it need a speedup?

- A) certainly
- B) no, a person will not notice
- C) yes, with threads
- D) yes, with `unsafe`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 How is `read_line` with `clear` better than `lines()`?

<details>
<summary>Answer</summary>


One string is reused: there is no allocation for every record. → [Basics](basics.en.md)


</details>

## 6. 🟡 `files.par_iter().map(f).collect::<Vec<_>>()` returns the results:

- A) in a random order
- B) in the order of `files`
- C) by the time of readiness
- D) sorted

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Every element is processed in 20 ns. `par_iter`:

- A) speeds up by the number of cores
- B) may slow down: handing out costs more than the work
- C) does not compile
- D) has no effect

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Reading is faster than processing, memory grows. What to take?

- A) `mpsc::channel`
- B) `mpsc::sync_channel(n)`
- C) more memory
- D) `Vec`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is output from `par_iter` not printed at once?

<details>
<summary>Answer</summary>


Threads wait for the lock of stdout, and the order of lines is random. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A benchmark shows 0 ns. The reason:

- A) very fast code
- B) the optimizer threw away the unused result
- C) a clock error
- D) the cache

<details>
<summary>Answer</summary>


**B.** `black_box`. → [Expert](expert.en.md)


</details>

## 11. 🔴 The second run of a search over a folder is three times faster than the first. Why?

<details>
<summary>Answer</summary>


The files are already in the page cache of the OS. Compare in the same state. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is it better not to distribute a file built with `target-cpu=native`?

<details>
<summary>Answer</summary>


It may use instructions another processor does not have and will crash. → [Expert](expert.en.md)


</details>
