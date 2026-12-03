---
title: "Quiz: Processes and signals"
lang: en
track: linux
kind: module
doc: quiz
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-03
---

# Quiz: Processes and signals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which signal does `kill` send by default?

- A) `INT` (2)
- B) `TERM` (15)
- C) `KILL` (9)
- D) `HUP` (1)

<details><summary>Answer</summary>

**B.** It is a polite request to exit.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What exit code does a process killed with `kill -9` have?

- A) 143
- B) 0
- C) 137
- D) 9

<details><summary>Answer</summary>

**C.** 128 + 9 = 137.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `$!` hold?

- A) The PID of the shell
- B) The exit code
- C) The parent's PID
- D) The PID of the last background process

<details><summary>Answer</summary>

**D.** `$$` is the shell, `$PPID` is the shell's parent.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `kill -0 PID` do?

- A) Checks that the process exists
- B) Terminates the process
- C) Pauses the process
- D) Checks nothing

<details><summary>Answer</summary>

**A.** No signal is sent; exit code 0 or 1.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `trap '' TERM` do in a script?

- A) Nothing
- B) Ignores `TERM`
- C) Catches `TERM` and exits
- D) Blocks `KILL`

<details><summary>Answer</summary>

**B.** `KILL` still works.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `Z` in `STAT` mean?

- A) Stopped
- B) High priority
- C) A zombie
- D) Sleep

<details><summary>Answer</summary>

**C.** The process finished but the parent has not collected the code.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to get rid of a zombie?

- A) `kill -9` the zombie
- B) `renice`
- C) Restart `ps`
- D) Deal with the parent

<details><summary>Answer</summary>

**D.** A zombie is already dead; the parent's `wait` or adoption by PID 1 removes it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which signal moves a process into state `T`?

- A) `STOP`
- B) `TERM`
- C) `USR1`
- D) `CONT`

<details><summary>Answer</summary>

**A.** `CONT` puts it back to work.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `nohup` do?

- A) Catches `KILL`
- B) Ignores `HUP`, the process outlives the terminal
- C) Raises priority
- D) Runs in a container

<details><summary>Answer</summary>

**B.** For services systemd is better.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does `yes | head -1` give `PIPESTATUS` `141 0`?

- A) A `bash` bug
- B) `yes` was killed by `KILL`
- C) `yes` got `SIGPIPE` (128+13)
- D) `head` crashed

<details><summary>Answer</summary>

**C.** The reading side closed first.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why does `wait 99999` return 127?

- A) No such PID exists
- B) `wait` takes no numbers
- C) No permissions
- D) The process is not the shell's child

<details><summary>Answer</summary>

**D.** `wait` waits only for its own children.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What is special about PID 1?

- A) The kernel does not deliver signals to it without a handler
- B) It cannot be started
- C) It cannot have children
- D) It is always root at `nice -20`

<details><summary>Answer</summary>

**A.** In a container an application running as PID 1 must handle `TERM` itself.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 How to recognise a process started with `exec -a`?

- A) It is impossible to tell
- B) `comm` and `args` differ in `ps`
- C) It is marked `Z`
- D) It gets PID 1

<details><summary>Answer</summary>

**B.** `pkill -f` matches `args`, `pkill` without `-f` matches `comm`.
→ [Expert theory](expert.en.md)

</details>
