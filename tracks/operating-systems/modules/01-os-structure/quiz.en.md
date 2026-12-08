---
title: "Quiz: what an operating system does"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: what an operating system does

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How does a program read the disk?

- A) by commanding the device directly
- B) through a system call
- C) through another user program

<details><summary>Answer</summary>

**B.** Only the kernel can access devices. User code cannot do it itself (A) or via an equally unprivileged process (C).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens to a privileged instruction in user mode?

- A) it runs
- B) a fault, the kernel takes over
- C) it is always silently skipped

<details><summary>Answer</summary>

**B.** The processor forbids it and hands control to the OS. Otherwise there would be no isolation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import errno

try:
    open("missing")
except OSError as e:
    print(errno.errorcode[e.errno])
```

<details><summary>Answer</summary>

```text
ENOENT
```

"No such file or directory".
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does exit code 0 mean?

<details><summary>Answer</summary>

Success.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why buffer?

<details><summary>Answer</summary>

Fewer costly kernel entries.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the flaw: data is considered on disk after `f.write`

<details><summary>Answer</summary>

They may be in the process buffer or kernel cache; use `flush` and `fsync`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Name three ways into the kernel

<details><summary>Answer</summary>

System call, exception, interrupt.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is a microkernel more robust?

<details><summary>Answer</summary>

A driver crash in a separate process does not bring down the kernel.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is the vDSO?

<details><summary>Answer</summary>

Kernel-provided code mapped into the process so some calls avoid a mode switch.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A program copies a large file slowly. What do you check?

<details><summary>Key points of a good answer</summary>

- Read block size and number of system calls.
- Buffering.
- Excess `fsync`.
- In-kernel copy facilities (`shutil` uses them).
- Device speed itself.

→ [Expert](expert.en.md)

</details>
