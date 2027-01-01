---
title: "Quiz: 08 · OS interfaces"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · OS interfaces

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a descriptor?

- A) a pointer to a file
- B) the number of an open file in a process
- C) the name of a file
- D) a size

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Where are the data right after a successful `write`?

- A) on the disk
- B) in the kernel's memory
- C) in the buffer of `File`
- D) nowhere

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 When to read `errno`?

<details>
<summary>Answer</summary>


Right after a failed call, before any other. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why does the log throw the end away on opening?

- A) it saves space
- B) the last record might have been cut
- C) there is a header
- D) for sorting

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Which type closes a descriptor itself?

- A) `RawFd`
- B) `BorrowedFd`
- C) `OwnedFd`
- D) `i32`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 6. 🟡 `write` returned 100 of 300. What to do?

- A) return an error
- B) write the other 200
- C) repeat all 300
- D) nothing

<details>
<summary>Answer</summary>


**B.** This is what `write_all` does. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The order of a reliable file replacement?

<details>
<summary>Answer</summary>


Write a temporary one, `sync_all`, `rename`, `sync_all` of the folder. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Another process cut a file under `mmap`. What happens at a read?

- A) `Err`
- B) zeros
- C) the signal `SIGBUS`
- D) a panic

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Two threads read one `File` with `seek` and `read`. What is wrong?

<details>
<summary>Answer</summary>


The position is common, they throw each other off. `read_exact_at` is needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does `epoll_wait` return?

- A) all descriptors
- B) only the ready ones
- C) data
- D) the first by number

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A `write` to a socket returned `Ok`. Has the other side received the data?

<details>
<summary>Answer</summary>


Unknown: your own kernel accepted them. An answer of the protocol is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why must a failed `fsync` not be repeated?

- A) it may be
- B) the kernel might have dropped the unwritten pages, and the repetition "succeeds"
- C) the disk is busy
- D) the file is closed

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>
