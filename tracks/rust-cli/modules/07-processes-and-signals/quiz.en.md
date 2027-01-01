---
title: "Quiz: 07 · Processes and signals"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Processes and signals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Command::new("git").arg("pull").output()` returned `Ok`. This means:

- A) git downloaded the changes
- B) git started and ended; `status` shows success
- C) the output is empty
- D) git is installed and updated

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The file name `a b.txt` is passed through `.arg(name)`. Are quotes needed?

- A) yes, otherwise there will be two arguments
- B) no, it is already one argument
- C) only on Linux
- D) `\ ` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `Ctrl+C` do to a Rust program by default?

- A) calls destructors and ends it
- B) ends it at once, without destructors
- C) causes a panic
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `sort` has received all the data but does not end. The likely reason:

- A) little memory
- B) its stdin is not closed
- C) no `LC_ALL`
- D) `kill` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does the `Ctrl+C` handler only set a flag?

<details>
<summary>Answer</summary>


It runs at any moment; cleaning up and saving are safe in the main code, which knows its state. → [Basics](basics.en.md)


</details>

## 6. 🟡 A program writes a megabyte to `cat`, then reads the answer, and hangs. Why?

- A) `cat` is slow
- B) the buffers of the pipes are full, both sides wait
- C) no `flush`
- D) an encoding error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A `Child` went out of scope. The process is:

- A) killed
- B) still working
- C) paused
- D) ended softly

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `--` before a file name?

- A) a comment
- B) a name starting with `-` will not become a flag
- C) a speedup
- D) Rust requires it

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 5000 files have to be processed by an external program. Why not 5000 `spawn` at once?

<details>
<summary>Answer</summary>


Memory, descriptors and cores are finite. Limit the number of simultaneous processes. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 After `child.kill()` a program started by the child keeps working. The solution:

- A) `kill` twice
- B) a process group
- C) `wait`
- D) `SIGKILL`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why must `println!` not be called in a real signal handler?

<details>
<summary>Answer</summary>


It takes a lock and may allocate memory: if the signal interrupted code that already holds them, the process hangs. → [Expert](expert.en.md)


</details>

## 12. 🔴 How does `exec` differ from `status` followed by `exit(code)`?

<details>
<summary>Answer</summary>


`exec` replaces the process: the number and the terminal are the same, signals go straight to the new program, there is no parent in memory. It returns only on a start error. → [Expert](expert.en.md)


</details>
