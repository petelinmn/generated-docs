---
title: "Quiz: Performance and troubleshooting"
lang: en
track: linux
kind: module
doc: quiz
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Quiz: Performance and troubleshooting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Load average 6 on 2 cores means:

- A) 6 users are active
- B) There is a task queue
- C) 6% of CPU is used
- D) All is fine

<details><summary>Answer</summary>

**B.** The load is three times the core count.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which `free` column answers "how much memory is available"?

- A) `shared`
- B) `used`
- C) `available`
- D) `free`

<details><summary>Answer</summary>

**C.** It accounts for reclaimable cache.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to check inodes?

- A) `du -sh`
- B) `free -h`
- C) `ls -l`
- D) `df -i`

<details><summary>Answer</summary>

**D.** `-i` shows inodes.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `lsof` show?

- A) Open files and sockets
- B) System calls
- C) CPU load
- D) Directory sizes

<details><summary>Answer</summary>

**A.** For calls use strace.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The first line of `vmstat 1` should be:

- A) Doubled
- B) Skipped: it is the average since boot
- C) Treated as the most accurate
- D) Treated as the peak

<details><summary>Answer</summary>

**B.** The next lines cover the interval.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A program fails silently. What reveals a missing file?

- A) `iostat -x`
- B) `uptime`
- C) `strace -f -e trace=%file`
- D) `free -h`

<details><summary>Answer</summary>

**C.** Look for `ENOENT`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to free space held by a deleted open file?

- A) Run `rm` again
- B) `df -i`
- C) Remount `/proc`
- D) Restart the process or make it reopen the file

<details><summary>Answer</summary>

**D.** Space is freed when the descriptor closes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `pidstat` do?

- A) Per-process statistics over time
- B) Kills processes
- C) Shows PID 1
- D) Changes priority

<details><summary>Answer</summary>

**A.** It is part of sysstat.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `kill -9` not kill a zombie?

- A) It blocked the signal
- B) It has already exited
- C) Root is needed
- D) It is in the kernel

<details><summary>Answer</summary>

**B.** Only a process table entry remains.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A container limited to 1 CPU shows all host cores in `nproc`. This is:

- A) The limit does not work
- B) A sign of root
- C) Expected: a CPU quota does not hide cores
- D) A Docker bug

<details><summary>Answer</summary>

**C.** The limit is set in the cgroup.
→ [Expert theory](expert.en.md)

</details>
